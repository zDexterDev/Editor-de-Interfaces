using System;
using System.IO;
using System.Text.Json;
using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    /// <summary>
    /// Gerencia salvamento e carregamento de configuraÃ§Ãµes
    /// </summary>
    public class ConfigService
    {
        private static readonly string ConfigFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PatcherEditor"
        );
        
        private static readonly string ConfigFile = Path.Combine(ConfigFolder, "settings.json");

        /// <summary>
        /// Carrega configuraÃ§Ã£o salva ou retorna padrÃ£o
        /// </summary>
        public static EditorConfig Load()
        {
            try
            {
                if (!File.Exists(ConfigFile))
                    return new EditorConfig();

                var json = File.ReadAllText(ConfigFile);
                var cfg = JsonSerializer.Deserialize<EditorConfig>(json) ?? new EditorConfig();
                foreach (var p in cfg.RecentProjects)
                {
                    if (string.IsNullOrWhiteSpace(p.Name))
                    {
                        p.Name = p.Mode == EditorMode.Patcher ? "Projeto Patcher" : "Projeto Interface";
                    }
                }
                return cfg;
            }
            catch
            {
                return new EditorConfig();
            }
        }

        /// <summary>
        /// Salva configuraÃ§Ã£o
        /// </summary>
        public static void Save(EditorConfig config)
        {
            try
            {
                Directory.CreateDirectory(ConfigFolder);
                
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(config, options);
                
                File.WriteAllText(ConfigFile, json);
            }
            catch (Exception ex)
            {
                // Log error but don't crash
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar config: {ex.Message}");
            }
        }

        /// <summary>
        /// Adiciona projeto aos recentes
        /// </summary>
        public static void AddRecentProject(EditorConfig config, RecentProject project)
        {
            if (string.IsNullOrWhiteSpace(project.Name))
            {
                project.Name = project.Mode == EditorMode.Patcher ? "Projeto Patcher" : "Projeto Interface";
            }
            // Remove se jÃ¡ existe
            config.RecentProjects.RemoveAll(p => 
                p.Mode == project.Mode && 
                (p.SkinFilePath == project.SkinFilePath || 
                 p.InterfacesFolder == project.InterfacesFolder));

            // Adiciona no topo
            project.LastOpened = DateTime.Now;
            config.RecentProjects.Insert(0, project);

            // MantÃ©m apenas os 10 mais recentes
            if (config.RecentProjects.Count > 10)
                config.RecentProjects.RemoveRange(10, config.RecentProjects.Count - 10);

            Save(config);
        }
    }
}

