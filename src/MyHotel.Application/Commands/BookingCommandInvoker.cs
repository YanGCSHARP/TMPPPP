namespace MyHotel.Application.Commands;

/// <summary>
/// Invoker паттерна Command.
/// Выполняет команды и сохраняет историю для потенциального Undo.
/// </summary>
public class BookingCommandInvoker
{
    private readonly Stack<IBookingCommand> _history = new();

    /// <summary>Количество выполненных команд в истории.</summary>
    public int HistoryCount => _history.Count;

    /// <summary>Выполнить команду и поместить в историю.</summary>
    public async Task ExecuteAsync(IBookingCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Console.WriteLine($"[INVOKER] Executing command: {command.CommandName}");
        await command.ExecuteAsync(ct);
        _history.Push(command);
        Console.WriteLine($"[INVOKER] Command '{command.CommandName}' completed. History depth: {_history.Count}");
    }

    /// <summary>Отменить последнюю выполненную команду.</summary>
    public async Task UndoLastAsync(CancellationToken ct = default)
    {
        if (_history.Count == 0)
            throw new InvalidOperationException("No commands to undo.");

        var command = _history.Pop();
        Console.WriteLine($"[INVOKER] Undoing command: {command.CommandName}");
        await command.UndoAsync(ct);
        Console.WriteLine($"[INVOKER] Undo of '{command.CommandName}' completed. History depth: {_history.Count}");
    }

    /// <summary>Можно ли выполнить Undo.</summary>
    public bool CanUndo => _history.Count > 0;

    /// <summary>Очистить историю (например, после фиксации транзакции).</summary>
    public void ClearHistory() => _history.Clear();
}
