using MyHotel.Domain.Entities;
using MyHotel.Domain.Policies;

namespace MyHotel.Domain.Factories;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: ABSTRACT FACTORY (Порождающий #3)
/// ══════════════════════════════════════════════════════════════
///
///  Создаёт согласованное семейство объектов для категории номера:
///    • Room            — физический номер с набором удобств
///    • IPricingPolicy  — алгоритм расчёта стоимости
///    • ICancellationPolicy — правила отмены
///
///  Конкретные фабрики:
///    • LuxuryRoomFactory  — luxury-семейство
///    • BudgetRoomFactory  — budget-семейство
/// ══════════════════════════════════════════════════════════════
/// </summary>
public interface IRoomFactory
{
    /// <summary>Создать номер с предустановленными удобствами.</summary>
    Room CreateRoom(Guid hotelId, string roomNumber, int floor);

    /// <summary>Создать политику ценообразования, согласованную с категорией.</summary>
    IPricingPolicy CreatePricingPolicy();

    /// <summary>Создать политику отмены, согласованную с категорией.</summary>
    ICancellationPolicy CreateCancellationPolicy();

    /// <summary>Удобный метод: создать Room + обе политики одним вызовом.</summary>
    RoomPackage CreateRoomPackage(Guid hotelId, string roomNumber, int floor);
}
