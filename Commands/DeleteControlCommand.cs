using PatcherEditor.Models;
using System.Collections.Generic;

namespace PatcherEditor.Commands
{
    public class DeleteControlCommand : IEditorCommand
    {
        private readonly List<ControlData> _controls;
        private readonly ControlData _control;
        private readonly int _index;

        public DeleteControlCommand(List<ControlData> controls, ControlData control)
        {
            _controls = controls;
            _control = control;
            _index = controls.IndexOf(control);
        }

        public void Execute()
        {
            _controls.Remove(_control);
        }

        public void Undo()
        {
            _controls.Insert(_index, _control);
        }
    }
}
