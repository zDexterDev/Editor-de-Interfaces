using System.Collections.Generic;
using System.IO;
using System.Linq;
using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    public static class ValidationService
    {
        // Verifica se um controle está fora dos limites da janela
        public static bool IsOutOfBounds(ControlData control, int winWidth, int winHeight)
        {
            if (control.X < 0 || control.Y < 0) return true;
            if (control.X + control.Width > winWidth) return true;
            if (control.Y + control.Height > winHeight) return true;
            return false;
        }

        // Verifica se as imagens referenciadas existem
        public static List<string> CheckMissingAssets(ControlData control, string rootPath)
        {
            var missing = new List<string>();
            
            CheckAsset(control.ImageNormal, rootPath, missing);
            CheckAsset(control.ImageHover, rootPath, missing);
            CheckAsset(control.ImagePressed, rootPath, missing);
            
            return missing;
        }

        private static void CheckAsset(string relativePath, string root, List<string> missing)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            var fullPath = Path.Combine(root, relativePath);
            if (!File.Exists(fullPath))
            {
                missing.Add(relativePath);
            }
        }

        // VALIDAÇÃO COMPLETA DO SKIN
        public static List<string> ValidateSkin(SkinConfig skin, string imageRootPath)
        {
            var errors = new List<string>();

            // Validação de configuração
            if (skin.Config.WindowWidth <= 0)
                errors.Add("❌ Largura da janela deve ser maior que zero");
            
            if (skin.Config.WindowHeight <= 0)
                errors.Add("❌ Altura da janela deve ser maior que zero");

            // Validação de background
            if (string.IsNullOrEmpty(skin.Background))
            {
                errors.Add("⚠️ Background não definido");
            }
            else
            {
                var bgPath = Path.Combine(imageRootPath, skin.Background);
                if (!File.Exists(bgPath))
                    errors.Add($"❌ Background não encontrado: {skin.Background}");
            }

            // Validação de controles
            var controlNames = new HashSet<string>();
            
            foreach (var ctrl in skin.Controls)
            {
                // Nome duplicado
                if (!controlNames.Add(ctrl.Name))
                    errors.Add($"❌ Nome duplicado: {ctrl.Name}");

                // Nome vazio
                if (string.IsNullOrWhiteSpace(ctrl.Name))
                    errors.Add($"❌ Controle sem nome na posição ({ctrl.X}, {ctrl.Y})");

                // Dimensões absurdas
                if (ctrl.Width <= 0 || ctrl.Width > 5000)
                    errors.Add($"❌ {ctrl.Name}: Largura inválida ({ctrl.Width})");
                
                if (ctrl.Height <= 0 || ctrl.Height > 5000)
                    errors.Add($"❌ {ctrl.Name}: Altura inválida ({ctrl.Height})");

                // Fora dos limites
                if (IsOutOfBounds(ctrl, skin.Config.WindowWidth, skin.Config.WindowHeight))
                    errors.Add($"❌ {ctrl.Name}: Fora dos limites da janela");

                // Imagem Normal obrigatória
                // Imagem Normal obrigatória (Exceto para NewsFrame e WebBrowser)
                bool isWebControl = ctrl.Name.ToLower().Contains("news") || ctrl.Name.ToLower().Contains("web") || ctrl.Name.ToLower().Contains("browser");
                
                if (string.IsNullOrEmpty(ctrl.ImageNormal))
                {
                    if (!isWebControl)
                    {
                        errors.Add($"❌ {ctrl.Name}: Imagem Normal obrigatória. (Se for um container vazio, use um nome como 'NewsFrame' ou adicione 'Web' ao nome)");
                    }
                }
                else
                {
                    var imgPath = Path.Combine(imageRootPath, ctrl.ImageNormal);
                    if (!File.Exists(imgPath))
                        errors.Add($"❌ {ctrl.Name}: Imagem Normal não encontrada ({ctrl.ImageNormal})");
                }

                // Hover/Pressed sem Normal
                if (!string.IsNullOrEmpty(ctrl.ImageHover) && string.IsNullOrEmpty(ctrl.ImageNormal))
                    errors.Add($"⚠️ {ctrl.Name}: Hover definido sem Normal");
                
                if (!string.IsNullOrEmpty(ctrl.ImagePressed) && string.IsNullOrEmpty(ctrl.ImageNormal))
                    errors.Add($"⚠️ {ctrl.Name}: Pressed definido sem Normal");

                // Verificar se Hover/Pressed existem (se definidos)
                if (!string.IsNullOrEmpty(ctrl.ImageHover))
                {
                    var hoverPath = Path.Combine(imageRootPath, ctrl.ImageHover);
                    if (!File.Exists(hoverPath))
                        errors.Add($"⚠️ {ctrl.Name}: Imagem Hover não encontrada ({ctrl.ImageHover})");
                }

                if (!string.IsNullOrEmpty(ctrl.ImagePressed))
                {
                    var pressedPath = Path.Combine(imageRootPath, ctrl.ImagePressed);
                    if (!File.Exists(pressedPath))
                        errors.Add($"⚠️ {ctrl.Name}: Imagem Pressed não encontrada ({ctrl.ImagePressed})");
                }
            }

            return errors;
        }

        // REAL-TIME VALIDATION HELPERS
        
        public static bool IsValidInteger(string text, out int result, bool mustBePositive = false)
        {
            if (int.TryParse(text, out result))
            {
                if (mustBePositive && result < 0) return false;
                return true;
            }
            return false;
        }

        public static bool IsValidName(string name, IEnumerable<ControlData> existingControls, ControlData currentControl, out string errorMessage)
        {
            errorMessage = "";
            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Nome não pode ser vazio";
                return false;
            }

            // Check for duplicates
            if (existingControls.Any(c => c != currentControl && c.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Nome já existe";
                return false;
            }

            return true;
        }
    }
}
