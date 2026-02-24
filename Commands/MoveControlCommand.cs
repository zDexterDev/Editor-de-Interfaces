using System.Windows.Controls;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    // Comando para mover um controle visualmente e nos dados
    public class MoveControlCommand : IEditorCommand
    {
        private ControlData _control;
        private int _oldX, _oldY;
        private int _newX, _newY;
        private Canvas _canvas; // Referência para atualizar visual se necessário (opcional)

        public MoveControlCommand(ControlData control, int newX, int newY)
        {
            _control = control;
            _oldX = control.X;
            _oldY = control.Y;
            _newX = newX;
            _newY = newY;
        }

        public void Execute()
        {
            _control.X = _newX;
            _control.Y = _newY;
        }

        public void Undo()
        {
            _control.X = _oldX;
            _control.Y = _oldY;
        }
    }
}
