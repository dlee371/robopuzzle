using Game.Core;
using Game.Web.Session;
using static Game.Tests.Programs;

namespace Game.Tests;

public class ProgramEditorTests
{
    private static ProgramEditor EditorWith(params Command[] commands)
    {
        var editor = new ProgramEditor();
        foreach (var command in commands) editor.Add(command);
        return editor;
    }

    private static readonly Command Draw50 = Draw(Reagent.S1, 50);

    [Fact]
    public void Commands_can_be_deleted_and_moved()
    {
        var editor = EditorWith(Pick, Draw50, Eject);
        editor.Move(2, -1);
        Assert.Equal([Pick, Eject, Draw50], editor.Commands);
        editor.RemoveAt(0);
        Assert.Equal([Eject, Draw50], editor.Commands);
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(1, 1)]
    public void Moving_past_an_end_changes_nothing(int index, int offset)
    {
        var editor = EditorWith(Pick, Eject);
        editor.Move(index, offset);
        Assert.Equal([Pick, Eject], editor.Commands);
        editor.Undo();
        Assert.Equal([Pick], editor.Commands);
    }

    [Fact]
    public void Undo_reverses_every_kind_of_edit_in_order()
    {
        var editor = EditorWith(Pick, Draw50, Eject);
        editor.Move(0, 1);
        editor.RemoveAt(1);
        editor.Clear();
        Assert.Empty(editor.Commands);

        editor.Undo();
        Assert.Equal([Draw50, Eject], editor.Commands);
        editor.Undo();
        Assert.Equal([Draw50, Pick, Eject], editor.Commands);
        editor.Undo();
        Assert.Equal([Pick, Draw50, Eject], editor.Commands);
        editor.Undo();
        editor.Undo();
        editor.Undo();
        Assert.False(editor.CanUndo);
        Assert.Empty(editor.Commands);
    }
}
