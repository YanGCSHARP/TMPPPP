using MyHotel.Domain.Enums;

namespace MyHotel.Domain.Entities;

public class User : EntityBase
{
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() : base() { }

    public User(string username, string email, string passwordHash,
                UserRole role = UserRole.Guest)
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
        Role = role;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
    public void ChangeRole(UserRole newRole) => Role = newRole;

    public void UpdatePasswordHash(string newHash) =>
        PasswordHash = newHash ?? throw new ArgumentNullException(nameof(newHash));
}
