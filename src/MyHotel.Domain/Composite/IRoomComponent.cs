using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Composite;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: COMPOSITE (Структурный #9)
/// ══════════════════════════════════════════════════════════════
///
///  Компонент — общий интерфейс для одиночного номера и пакета.
///  Позволяет Booking ссылаться как на Room, так и на
///  RoomPackage (Room + завтрак + SPA + трансфер).
/// ══════════════════════════════════════════════════════════════
/// </summary>
public interface IRoomComponent
{
    /// <summary>Суммарная стоимость компонента за одну ночь.</summary>
    Money GetPrice();

    /// <summary>Описание компонента (рекурсивное для композитов).</summary>
    string GetDescription();
}
