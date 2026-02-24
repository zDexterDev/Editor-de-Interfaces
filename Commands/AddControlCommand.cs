using PatcherEditor.Models;
using System.Collections.Generic;

namespace PatcherEditor.Commands
{
    public class AddControlCommand : IEditorCommand
    {
        private readonly List<ControlData> _controls;
        private readonly ControlData _control;

        public AddControlCommand(List<ControlData> controls, ControlData control)
        {
            _controls = controls;
            _control = control;
        }

        public void Execute()
        {
            _controls.Add(_control);
        }

        public void Undo()
        {
            _controls.Remove(_control);
        }
    }
}
