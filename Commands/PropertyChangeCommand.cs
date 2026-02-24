using System.Reflection;
using PatcherEditor.Models;

namespace PatcherEditor.Commands
{
    // Comando genérico para alteração de propriedades via Reflection ou acesso direto
    public class PropertyChangeCommand : IEditorCommand
    {
        private ControlData _target;
        private string _propertyName;
        private object _oldValue;
        private object _newValue;

        public PropertyChangeCommand(ControlData target, string propertyName, object newValue)
        {
            _target = target;
            _propertyName = propertyName;
            _newValue = newValue;
            
            // Captura valor antigo via Reflection
            var propInfo = typeof(ControlData).GetProperty(propertyName);
            if (propInfo != null)
            {
                _oldValue = propInfo.GetValue(target);
            }
        }

        public void Execute()
        {
            SetProperty(_newValue);
        }

        public void Undo()
        {
            SetProperty(_oldValue);
        }

        private void SetProperty(object val)
        {
             var propInfo = typeof(ControlData).GetProperty(_propertyName);
             if (propInfo != null)
             {
                 // Conversão segura se necessário (simples aqui)
                 propInfo.SetValue(_target, val);
             }
        }
    }
}
