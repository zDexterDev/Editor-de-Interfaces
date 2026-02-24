using System;
using System.Collections.Generic;

namespace PatcherEditor.Models
{
    /// <summary>
    /// Modo de edição do editor
    /// </summary>
    public enum EditorMode
    {
        Patcher,    // Editar skins do patcher
        Interface   // Editar interfaces do Perfect World
    }

    /// <summary>
    /// Configuração do editor (salva em %AppData%)
    /// </summary>
    public class EditorConfig
    {
        public EditorMode Mode { get; set; } = EditorMode.Patcher;
        public string UiLanguage { get; set; } = "pt";
        public string UiTheme { get; set; } = "dark";
        
        // Modo Patcher
        public string SkinFilePath { get; set; } = "";
        
        // Modo Interface
        public string InterfacesFolder { get; set; } = "";
        public string SurfacesFolder { get; set; } = "";
        public string CurrentInterfaceFile { get; set; } = "";
        
        // Projetos Recentes
        public List<RecentProject> RecentProjects { get; set; } = new List<RecentProject>();
    }

    /// <summary>
    /// Representa um projeto recente
    /// </summary>
    public class RecentProject
    {
        public string Name { get; set; } = "";
        public EditorMode Mode { get; set; }
        public DateTime LastOpened { get; set; }
        
        // Modo Patcher
        public string SkinFilePath { get; set; } = "";
        
        // Modo Interface
        public string InterfacesFolder { get; set; } = "";
        public string SurfacesFolder { get; set; } = "";
        public string LastInterfaceFile { get; set; } = "";

        public string GetDisplayName()
        {
            if (Mode == EditorMode.Patcher)
                return $"📱 {Name} (Patcher)";
            else
                return $"🎮 {Name} (Interface)";
        }

        public string GetSubtitle()
        {
            if (Mode == EditorMode.Patcher)
                return SkinFilePath;
            else
                return $"{InterfacesFolder} | {LastInterfaceFile}";
        }
    }
}
