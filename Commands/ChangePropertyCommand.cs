using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    public class ChangePropertyCommand : IEditorCommand
    {
        private readonly ControlData _control;
        private readonly string _propertyName;
        private readonly object _oldValue;
        private readonly object _newValue;

        public ChangePropertyCommand(ControlData control, string propertyName, object oldValue, object newValue)
        {
            _control = control;
            _propertyName = propertyName;
            _oldValue = oldValue;
            _newValue = newValue;
        }

        public void Execute()
        {
            SetProperty(_newValue);
        }

        public void Undo()
        {
            SetProperty(_oldValue);
        }

        private void SetProperty(object value)
        {
            switch (_propertyName)
            {
                case "Name":
                    _control.Name = (string)value;
                    break;
                case "X":
                    _control.X = (int)value;
                    break;
                case "Y":
                    _control.Y = (int)value;
                    break;
                case "Width":
                    _control.Width = (int)value;
                    break;
                case "Height":
                    _control.Height = (int)value;
                    break;
                case "ImageNormal":
                    _control.ImageNormal = (string)value;
                    break;
                case "ImageHover":
                    _control.ImageHover = (string)value;
                    break;
                case "ImagePressed":
                    _control.ImagePressed = (string)value;
                    break;
                case "Text":
                    _control.Text = (string)value;
                    break;
            }
        }
    }
}
