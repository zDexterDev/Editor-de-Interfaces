using System;
using System.Collections.Generic;
using System.Linq;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    public enum AlignmentType
    {
        Left,
        CenterHorizontal,
        Right,
        Top,
        CenterVertical,
        Bottom,
        DistributeHorizontal,
        DistributeVertical
    }

    public class AlignControlsCommand : IEditorCommand
    {
        private readonly List<ControlData> _controls;
        private readonly AlignmentType _type;
        private readonly int _parentWidth;
        private readonly int _parentHeight;
        private readonly Dictionary<ControlData, Point> _oldPositions = new Dictionary<ControlData, Point>();
        private readonly Dictionary<ControlData, Point> _newPositions = new Dictionary<ControlData, Point>();

        public AlignControlsCommand(List<ControlData> controls, AlignmentType type, int parentWidth, int parentHeight)
        {
            _controls = controls;
            _type = type;
            _parentWidth = parentWidth;
            _parentHeight = parentHeight;

            // Save old positions
            foreach (var ctrl in _controls)
            {
                _oldPositions[ctrl] = new Point(ctrl.X, ctrl.Y);
            }

            CalculateNewPositions();
        }

        private void CalculateNewPositions()
        {
            if (_controls.Count == 0) return;

            // Single item selection: Align to Parent
            if (_controls.Count == 1)
            {
                var ctrl = _controls[0];
                int newX = ctrl.X;
                int newY = ctrl.Y;

                switch (_type)
                {
                    case AlignmentType.Left: newX = 0; break;
                    case AlignmentType.CenterHorizontal: newX = (_parentWidth - ctrl.Width) / 2; break;
                    case AlignmentType.Right: newX = _parentWidth - ctrl.Width; break;
                    case AlignmentType.Top: newY = 0; break;
                    case AlignmentType.CenterVertical: newY = (_parentHeight - ctrl.Height) / 2; break;
                    case AlignmentType.Bottom: newY = _parentHeight - ctrl.Height; break;
                }
                
                _newPositions[ctrl] = new Point(newX, newY);
                return;
            }

            // Multi selection: Align to Selection Bounds
            int minX = _controls.Min(c => c.X);
            int maxX = _controls.Max(c => c.X + c.Width);
            int minY = _controls.Min(c => c.Y);
            int maxY = _controls.Max(c => c.Y + c.Height);
            
            // For distribution
            var sortedByX = _controls.OrderBy(c => c.X).ToList();
            var sortedByY = _controls.OrderBy(c => c.Y).ToList();

            foreach (var ctrl in _controls)
            {
                int newX = ctrl.X;
                int newY = ctrl.Y;

                switch (_type)
                {
                    case AlignmentType.Left: newX = minX; break;
                    case AlignmentType.CenterHorizontal: newX = minX + ((maxX - minX) - ctrl.Width) / 2; break;
                    case AlignmentType.Right: newX = maxX - ctrl.Width; break;
                    case AlignmentType.Top: newY = minY; break;
                    case AlignmentType.CenterVertical: newY = minY + ((maxY - minY) - ctrl.Height) / 2; break;
                    case AlignmentType.Bottom: newY = maxY - ctrl.Height; break;
                    
                    case AlignmentType.DistributeHorizontal:
                        // Special handling below
                        break;
                    case AlignmentType.DistributeVertical:
                        // Special handling below
                        break;
                }
                _newPositions[ctrl] = new Point(newX, newY);
            }

            if (_type == AlignmentType.DistributeHorizontal && _controls.Count > 2)
            {
                int totalWidth = sortedByX.Last().X - sortedByX.First().X; // Distance from first start to last start
                // Or maybe distribute spaces evenly? Usually "Distribute Centers" or "Distribute Spacing".
                // Let's implement "Distribute Centers" for simplicity or "Distribute Space" if possible.
                // Standard design tool behavior: Distribute centers if items overlap significantly, or distribute spacing.
                
                // Let's do: Distribute Spacing between first and last item
                int startX = sortedByX.First().X;
                int endX = sortedByX.Last().X;
                double totalSpan = endX - startX;
                double step = totalSpan / (sortedByX.Count - 1);

                for (int i = 0; i < sortedByX.Count; i++)
                {
                    var c = sortedByX[i];
                    int targetX = (int)(startX + (step * i));
                    _newPositions[c] = new Point(targetX, c.Y);
                }
            }
            else if (_type == AlignmentType.DistributeVertical && _controls.Count > 2)
            {
                int startY = sortedByY.First().Y;
                int endY = sortedByY.Last().Y;
                double totalSpan = endY - startY;
                double step = totalSpan / (sortedByY.Count - 1);

                for (int i = 0; i < sortedByY.Count; i++)
                {
                    var c = sortedByY[i];
                    int targetY = (int)(startY + (step * i));
                    _newPositions[c] = new Point(c.X, targetY);
                }
            }
        }

        public void Execute()
        {
            foreach (var kvp in _newPositions)
            {
                kvp.Key.X = (int)kvp.Value.X;
                kvp.Key.Y = (int)kvp.Value.Y;
            }
        }

        public void Undo()
        {
            foreach (var kvp in _oldPositions)
            {
                kvp.Key.X = (int)kvp.Value.X;
                kvp.Key.Y = (int)kvp.Value.Y;
            }
        }
    }
}
