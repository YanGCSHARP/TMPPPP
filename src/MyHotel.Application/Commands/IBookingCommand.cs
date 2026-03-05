namespace MyHotel.Application.Commands;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: COMMAND (Поведенческий #14)
/// ══════════════════════════════════════════════════════════════
///
///  Инкапсулирует запрос как объект.
///  Поддерживает Execute / Undo для истории операций.
/// </summary>
public interface IBookingCommand
{
    /// <summary>Имя команды (для логирования / аудита).</summary>
    string CommandName { get; }

    /// <summary>Выполнить команду.</summary>
    Task ExecuteAsync(CancellationToken ct = default);

    /// <summary>Отменить команду (откатить действие).</summary>
    Task UndoAsync(CancellationToken ct = default);
}
