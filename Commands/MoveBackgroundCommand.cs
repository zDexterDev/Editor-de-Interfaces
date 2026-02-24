using System.Windows;
using System.Windows.Controls;

namespace PatcherEditor.Commands
{
    public class MoveBackgroundCommand : IEditorCommand
    {
        private readonly System.Windows.Controls.Image _background;
        private readonly Thickness _oldMargin;
        private readonly Thickness _newMargin;

        public MoveBackgroundCommand(System.Windows.Controls.Image background, Thickness oldMargin, Thickness newMargin)
        {
            _background = background;
            _oldMargin = oldMargin;
            _newMargin = newMargin;
        }

        public void Execute()
        {
            _background.Margin = _newMargin;
        }

        public void Undo()
        {
            _background.Margin = _oldMargin;
        }
    }
}
