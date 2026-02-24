using System.Collections.Generic;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    public class ReorderControlCommand : IEditorCommand
    {
        private readonly List<ControlData> _collection;
        private readonly ControlData _control;
        private readonly int _oldIndex;
        private readonly int _newIndex;

        public ReorderControlCommand(List<ControlData> collection, ControlData control, int newIndex)
        {
            _collection = collection;
            _control = control;
            _oldIndex = collection.IndexOf(control);
            _newIndex = newIndex;
        }

        public void Execute()
        {
            if (_oldIndex < 0 || _newIndex < 0 || _newIndex >= _collection.Count) return;

            _collection.RemoveAt(_oldIndex);
            _collection.Insert(_newIndex, _control);
        }

        public void Undo()
        {
            if (_oldIndex < 0 || _newIndex < 0 || _newIndex >= _collection.Count) return;
            
            // Note that removing from newIndex is safe because we just put it there
            _collection.RemoveAt(_newIndex); 
            _collection.Insert(_oldIndex, _control);
        }
    }
}
