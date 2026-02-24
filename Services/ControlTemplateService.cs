using System.Collections.Generic;
using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    public enum ControlType
    {
        Generic,
        Button,
        Label,
        TextBox,
        CheckBox,
        Window
    }

    public class TemplateInfo
    {
        public string Name { get; set; }
        public ControlType Type { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }
    }

    public static class ControlTemplateService
    {
        public static ControlData CreateTemplate(ControlType type, int startX = 0, int startY = 0)
        {
            var control = new ControlData
            {
                X = startX,
                Y = startY,
                Name = type.ToString() + "_" + System.Guid.NewGuid().ToString().Substring(0, 4),
                ControlType = type.ToString().ToUpperInvariant()
            };

            switch (type)
            {
                case ControlType.Button:
                    control.Width = 100;
                    control.Height = 30;
                    control.ImageNormal = "btn_normal.png";
                    control.ImageHover = "btn_hover.png";
                    control.ImagePressed = "btn_pressed.png";
                    break;

                case ControlType.Label:
                    control.Width = 120;
                    control.Height = 20;
                    control.ImageNormal = "";
                    control.Text = "Novo texto";
                    break;

                case ControlType.TextBox:
                    control.Width = 150;
                    control.Height = 25;
                    control.ImageNormal = "input_bg.png";
                    break;

                case ControlType.CheckBox:
                    control.Width = 20;
                    control.Height = 20;
                    control.ImageNormal = "checkbox_unchecked.png";
                    control.ImagePressed = "checkbox_checked.png";
                    break;

                case ControlType.Window:
                    control.Width = 400;
                    control.Height = 300;
                    control.ImageNormal = "window_bg.png";
                    break;

                case ControlType.Generic:
                default:
                    control.Width = 50;
                    control.Height = 50;
                    control.ImageNormal = "control.png";
                    break;
            }

            return control;
        }

        public static List<string> GetAvailableTemplates()
        {
            return new List<string> { "Generic", "Button", "Label", "TextBox", "CheckBox", "Window" };
        }

        public static List<TemplateInfo> GetTemplates()
        {
            return new List<TemplateInfo>
            {
                new TemplateInfo { Name = "Botão", Type = ControlType.Button, Icon = "🆗", Description = "Botão padrão com estados normal/hover/pressed" },
                new TemplateInfo { Name = "Texto (Label)", Type = ControlType.Label, Icon = "📝", Description = "Rótulo de texto estático" },
                new TemplateInfo { Name = "Caixa de Texto", Type = ControlType.TextBox, Icon = "🔡", Description = "Campo de entrada de texto" },
                new TemplateInfo { Name = "Checkbox", Type = ControlType.CheckBox, Icon = "☑️", Description = "Caixa de seleção (On/Off)" },
                new TemplateInfo { Name = "Janela", Type = ControlType.Window, Icon = "🔲", Description = "Painel de fundo ou janela" },
                new TemplateInfo { Name = "Genérico", Type = ControlType.Generic, Icon = "⚙️", Description = "Controle vazio configurável" }
            };
        }
    }
}
