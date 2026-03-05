using MyHotel.Domain.Enums;

namespace MyHotel.Domain.Entities;

/// <summary>
/// Гость / клиент отеля.
/// </summary>
public class Customer : EntityBase
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Phone { get; private set; } = string.Empty;
    public int LoyaltyPoints { get; private set; }
    public NotificationType PreferredNotification { get; private set; }

    /// <summary>Связь с учётной записью (User). Может быть null для «гостевых» клиентов.</summary>
    public Guid? UserId { get; private set; }
    public User? User { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    private Customer() : base() { }

    public Customer(string firstName, string lastName, string email,
                    string phone = "",
                    NotificationType preferredNotification = NotificationType.Email,
                    Guid? userId = null)
    {
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Phone = phone;
        LoyaltyPoints = 0;
        PreferredNotification = preferredNotification;
        UserId = userId;
    }

    public void AddLoyaltyPoints(int points)
    {
        if (points < 0)
            throw new ArgumentException("Points cannot be negative.", nameof(points));
        LoyaltyPoints += points;
    }

    public bool SpendLoyaltyPoints(int points)
    {
        if (points < 0)
            throw new ArgumentException("Points cannot be negative.", nameof(points));
        if (LoyaltyPoints < points) return false;
        LoyaltyPoints -= points;
        return true;
    }

    public void UpdateContactInfo(string email, string phone)
    {
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Phone = phone;
    }

    public void SetPreferredNotification(NotificationType type) =>
        PreferredNotification = type;

    public void UpdateProfile(string firstName, string lastName, string phone)
    {
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        Phone = phone ?? string.Empty;
    }
}
