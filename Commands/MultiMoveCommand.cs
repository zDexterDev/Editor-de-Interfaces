using System.Collections.Generic;
using System.Linq;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    public class MultiMoveCommand : IEditorCommand
    {
        private readonly List<ControlData> _controls;
        private readonly List<(int OldX, int OldY)> _oldPositions;
        private readonly int _deltaX;
        private readonly int _deltaY;

        public MultiMoveCommand(List<ControlData> controls, int deltaX, int deltaY)
        {
            _controls = new List<ControlData>(controls);
            _deltaX = deltaX;
            _deltaY = deltaY;
            
            // Capture old positions (snapshot)
            _oldPositions = _controls.Select(c => (c.X - deltaX, c.Y - deltaY)).ToList();
        }
        
        // Constructor when we know start and end positions explicitly (e.g. from Drag end)
        public MultiMoveCommand(List<ControlData> controls, List<(int StartX, int StartY)> startPositions, int endDeltaX, int endDeltaY)
        {
             _controls = new List<ControlData>(controls);
             _oldPositions = startPositions;
             _deltaX = endDeltaX;
             _deltaY = endDeltaY;
        }

        public void Execute()
        {
            // We assume the controls are ALREADY at the new position if this is called after a drag
            // But if it's a redo, we need to apply delta
            
            // Actually, let's keep it simple: apply positions based on stored state
            // Re-applying logic might be tricky if we don't know if it was just dragged
            
            // Consistent approach: Set to Target Position
            for (int i = 0; i < _controls.Count; i++)
            {
                var (oldX, oldY) = _oldPositions[i];
                _controls[i].X = oldX + _deltaX;
                _controls[i].Y = oldY + _deltaY;
            }
        }

        public void Undo()
        {
            for (int i = 0; i < _controls.Count; i++)
            {
                var (oldX, oldY) = _oldPositions[i];
                _controls[i].X = oldX;
                _controls[i].Y = oldY;
            }
        }
    }
}
