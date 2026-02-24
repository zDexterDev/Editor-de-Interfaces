using System.Linq;
using System.Windows;
using System.Windows.Input;
using PatcherEditor.Models;
using PatcherEditor.Services;

namespace PatcherEditor.Windows
{
    public partial class ModeSelectionWindow : Window
    {
        public EditorMode SelectedMode { get; private set; }
        public RecentProject? SelectedRecentProject { get; private set; }
        public EditorConfig Config { get; private set; }
        
        // Resultados do wizard
        public string SkinFilePath { get; private set; } = "";
        public string InterfacesFolder { get; private set; } = "";
        public string SurfacesFolder { get; private set; } = "";
        public string SelectedInterfaceFile { get; private set; } = "";

        public ModeSelectionWindow()
        {
            InitializeComponent();
            
            // Carrega configuração
            Config = ConfigService.Load();
            
            // Popula lista de recentes
            LoadRecentProjects();
        }

        private void LoadRecentProjects()
        {
            if (Config.RecentProjects.Any())
            {
                LstRecentProjects.ItemsSource = Config.RecentProjects;
                TxtNoRecents.Visibility = Visibility.Collapsed;
            }
            else
            {
                TxtNoRecents.Visibility = Visibility.Visible;
            }
        }

        private void BtnPatcher_Click(object sender, RoutedEventArgs e)
        {
            SelectedMode = EditorMode.Patcher;
            SelectedRecentProject = null;
            
            // Mostra wizard
            var wizard = new SetupWizard(SelectedMode, Config);
            if (wizard.ShowDialog() == true)
            {
                SkinFilePath = wizard.SkinFilePath;
                DialogResult = true;
                Close();
            }
        }

        private void BtnInterface_Click(object sender, RoutedEventArgs e)
        {
            SelectedMode = EditorMode.Interface;
            SelectedRecentProject = null;
            
            // Mostra wizard
            var wizard = new SetupWizard(SelectedMode, Config);
            if (wizard.ShowDialog() == true)
            {
                InterfacesFolder = wizard.InterfacesFolder;
                SurfacesFolder = wizard.SurfacesFolder;
                // Não precisa mais do SelectedInterfaceFile - vai carregar todos
                DialogResult = true;
                Close();
            }
        }

        private void LstRecentProjects_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LstRecentProjects.SelectedItem is RecentProject project)
            {
                SelectedMode = project.Mode;
                SelectedRecentProject = project;
                
                // Carrega dados do projeto recente
                if (project.Mode == EditorMode.Patcher)
                {
                    SkinFilePath = project.SkinFilePath;
                }
                else
                {
                    InterfacesFolder = project.InterfacesFolder;
                    SurfacesFolder = project.SurfacesFolder;
                    // LastInterfaceFile é opcional - apenas para referência
                    SelectedInterfaceFile = project.LastInterfaceFile;
                }
                
                DialogResult = true;
                Close();
            }
        }
    }
}
