using System.Collections.Generic;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    public class MultiDeleteCommand : IEditorCommand
    {
        private readonly List<ControlData> _targetList;
        private readonly List<ControlData> _controlsToDelete;
        private readonly List<(ControlData Control, int Index)> _originalIndices;

        public MultiDeleteCommand(List<ControlData> targetList, List<ControlData> controlsToDelete)
        {
            _targetList = targetList;
            _controlsToDelete = new List<ControlData>(controlsToDelete);
            _originalIndices = new List<(ControlData, int)>();

            // Capture original indices to restore in correct order/position
            foreach (var ctrl in _controlsToDelete)
            {
                _originalIndices.Add((ctrl, _targetList.IndexOf(ctrl)));
            }
            
            // Sort by index descending to ensure safe deletion/insertion if needed (though List.Remove doesn't care)
            _originalIndices.Sort((a, b) => a.Index.CompareTo(b.Index));
        }

        public void Execute()
        {
            foreach (var ctrl in _controlsToDelete)
            {
                _targetList.Remove(ctrl);
            }
        }

        public void Undo()
        {
            // Re-insert roughly in order (though absolute index might be tricky if others moved, 
            // but for undo stack usually it works if we reverse op)
            
            // Best strategy for List restore: Sort by index and insert back
            _originalIndices.Sort((a, b) => a.Index.CompareTo(b.Index));
            
            foreach (var item in _originalIndices)
            {
                if (item.Index >= 0 && item.Index <= _targetList.Count)
                {
                    _targetList.Insert(item.Index, item.Control);
                }
                else
                {
                    _targetList.Add(item.Control);
                }
            }
        }
    }
}
