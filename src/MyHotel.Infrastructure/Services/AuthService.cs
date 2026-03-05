using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Repositories;

namespace MyHotel.Infrastructure.Services;

/// <summary>
/// Реализация IAuthService — регистрация, логин, смена пароля.
/// Использует SHA256 + salt для хэширования паролей и JWT для токенов.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ICustomerRepository _customers;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository users,
        ICustomerRepository customers,
        IConfiguration configuration)
    {
        _users = users;
        _customers = customers;
        _configuration = configuration;
    }

    public async Task<AuthResultDto> RegisterAsync(
        RegisterRequestDto request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Проверяем уникальность email
        var existingByEmail = await _users.GetByEmailAsync(request.Email, ct);
        if (existingByEmail is not null)
            throw new InvalidOperationException("User with this email already exists.");

        var existingByUsername = await _users.GetByUsernameAsync(request.Username, ct);
        if (existingByUsername is not null)
            throw new InvalidOperationException("Username is already taken.");

        // Хэшируем пароль
        var passwordHash = HashPassword(request.Password);

        // Создаём User с ролью Client
        var user = new User(request.Username, request.Email, passwordHash, UserRole.Client);
        await _users.AddAsync(user, ct);

        // Автоматически создаём Customer
        var (firstName, lastName) = ParseFullName(request.FullName, request.Username);
        var customer = new Customer(firstName, lastName, request.Email,
            request.Phone ?? "", NotificationType.Email, user.Id);
        await _customers.AddAsync(customer, ct);

        // Генерируем JWT
        var token = GenerateJwtToken(user, customer.Id);

        return new AuthResultDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CustomerId = customer.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(GetTokenLifetimeHours())
        };
    }

    public async Task<AuthResultDto> LoginAsync(
        LoginRequestDto request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Ищем по email или username
        var user = await _users.GetByEmailAsync(request.EmailOrUsername, ct)
                   ?? await _users.GetByUsernameAsync(request.EmailOrUsername, ct);

        if (user is null || !user.IsActive)
            throw new InvalidOperationException("Invalid credentials.");

        // Проверяем пароль
        if (!VerifyPassword(request.Password, user.PasswordHash))
            throw new InvalidOperationException("Invalid credentials.");

        // Ищем связанного Customer
        var customers = await _customers.GetAllAsync(ct);
        var customer = customers.FirstOrDefault(c => c.UserId == user.Id);

        var token = GenerateJwtToken(user, customer?.Id);

        return new AuthResultDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CustomerId = customer?.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(GetTokenLifetimeHours())
        };
    }

    public async Task ChangePasswordAsync(
        Guid userId, string currentPassword, string newPassword,
        CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct)
            ?? throw new InvalidOperationException("User not found.");

        if (!VerifyPassword(currentPassword, user.PasswordHash))
            throw new InvalidOperationException("Current password is incorrect.");

        var newHash = HashPassword(newPassword);
        user.UpdatePasswordHash(newHash);
        await _users.UpdateAsync(user, ct);
    }

    // ── Password hashing (SHA256 + salt) ──────────────────────

    private static string HashPassword(string password)
    {
        var salt = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);

        var hash = ComputeHash(password, salt);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts.Length != 2) return false;

        var salt = Convert.FromBase64String(parts[0]);
        var expectedHash = Convert.FromBase64String(parts[1]);
        var actualHash = ComputeHash(password, salt);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] ComputeHash(string password, byte[] salt)
    {
        using var hmac = new HMACSHA256(salt);
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    // ── JWT generation ────────────────────────────────────────

    private string GenerateJwtToken(User user, Guid? customerId)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSection["Key"] ?? "MyHotelSuperSecretKey12345678901234567890!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        if (customerId.HasValue)
            claims.Add(new Claim("customerId", customerId.Value.ToString()));

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"] ?? "MyHotel",
            audience: jwtSection["Audience"] ?? "MyHotelClient",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(GetTokenLifetimeHours()),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private int GetTokenLifetimeHours()
    {
        var val = _configuration.GetSection("Jwt")["TokenLifetimeHours"];
        return int.TryParse(val, out var h) ? h : 24;
    }

    private static (string firstName, string lastName) ParseFullName(string? fullName, string username)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return (username, "");

        var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2
            ? (parts[0], parts[1])
            : (parts[0], "");
    }
}
