using System.Collections.Generic;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    public class AddMultipleControlsCommand : IEditorCommand
    {
        private readonly List<ControlData> _collection;
        private readonly List<ControlData> _controlsToAdd;

        public AddMultipleControlsCommand(List<ControlData> collection, List<ControlData> controlsToAdd)
        {
            _collection = collection;
            _controlsToAdd = controlsToAdd;
        }

        public void Execute()
        {
            foreach (var ctrl in _controlsToAdd)
            {
                _collection.Add(ctrl);
            }
        }

        public void Undo()
        {
            foreach (var ctrl in _controlsToAdd)
            {
                _collection.Remove(ctrl);
            }
        }
    }
}
