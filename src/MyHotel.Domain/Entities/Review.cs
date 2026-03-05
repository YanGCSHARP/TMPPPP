namespace MyHotel.Domain.Entities;

/// <summary>
/// Отзыв гостя об отеле.
/// </summary>
public class Review : EntityBase
{
    public Guid HotelId { get; private set; }
    public Hotel? Hotel { get; private set; }

    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    /// <summary>Рейтинг от 1 до 5.</summary>
    public int Rating { get; private set; }

    public string Comment { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Review() : base() { }

    public Review(Guid hotelId, Guid customerId, int rating, string comment)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

        HotelId = hotelId;
        CustomerId = customerId;
        Rating = rating;
        Comment = comment ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateRating(int rating)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating));
        Rating = rating;
    }

    public void UpdateComment(string comment) =>
        Comment = comment ?? string.Empty;
}
