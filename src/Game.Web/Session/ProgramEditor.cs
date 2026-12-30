using Game.Core;

namespace Game.Web.Session;

/// <summary>The player's list of commands, with undo.</summary>
public sealed class ProgramEditor
{
    private readonly Stack<IReadOnlyList<Command>> _history = new();

    public IReadOnlyList<Command> Commands { get; private set; } = [];
    public bool CanUndo => _history.Count > 0;

    public void Add(Command command) => Change([.. Commands, command]);

    public void RemoveAt(int index) => Change([.. Commands.Where((_, i) => i != index)]);

    public void Clear()
    {
        if (Commands.Count > 0) Change([]);
    }

    /// <summary>Moves a command by one place. Moving past either end does nothing.</summary>
    public void Move(int index, int offset)
    {
        var target = index + offset;
        if (target < 0 || target >= Commands.Count) return;
        var changed = Commands.ToArray();
        (changed[index], changed[target]) = (changed[target], changed[index]);
        Change(changed);
    }

    public void Undo()
    {
        if (CanUndo) Commands = _history.Pop();
    }

    private void Change(IReadOnlyList<Command> commands)
    {
        _history.Push(Commands);
        Commands = commands;
    }
}
