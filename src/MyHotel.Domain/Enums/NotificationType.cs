namespace MyHotel.Domain.Enums;

/// <summary>
/// Способ уведомления гостя (используется Factory Method для создания уведомлений).
/// </summary>
public enum NotificationType
{
    Email = 0,
    Sms = 1
}
