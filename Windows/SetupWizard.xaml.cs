using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using PatcherEditor.Models;
using PatcherEditor.Services;
using System.Windows.Forms; // Para FolderBrowserDialog

namespace PatcherEditor.Windows
{
    public partial class SetupWizard : Window
    {
        private EditorMode _mode;
        private EditorConfig _config;
        private int _currentStep = 1;
        private int _totalSteps;

        // Resultados
        public string SkinFilePath { get; private set; } = "";
        public string InterfacesFolder { get; private set; } = "";
        public string SurfacesFolder { get; private set; } = "";
        public string SelectedInterfaceFile { get; private set; } = "";

        public SetupWizard(EditorMode mode, EditorConfig config)
        {
            InitializeComponent();
            
            _mode = mode;
            _config = config;
            _totalSteps = mode == EditorMode.Patcher ? 1 : 2; // Mudou de 3 para 2

            // Atualiza título
            this.Title = mode == EditorMode.Patcher 
                ? "Configuração - Modo Patcher" 
                : "Configuração - Modo Interface";

            ShowCurrentStep();
        }

        private void ShowCurrentStep()
        {
            // Esconde todos os painéis
            PnlPatcherStep1.Visibility = Visibility.Collapsed;
            PnlInterfaceStep1.Visibility = Visibility.Collapsed;
            PnlInterfaceStep2.Visibility = Visibility.Collapsed;
            PnlInterfaceStep3.Visibility = Visibility.Collapsed;

            // Atualiza subtítulo
            TxtSubtitle.Text = $"Passo {_currentStep} de {_totalSteps}";

            if (_mode == EditorMode.Patcher)
            {
                TxtTitle.Text = "Selecione o arquivo skin.xml";
                PnlPatcherStep1.Visibility = Visibility.Visible;
                BtnNext.Content = "Concluir";
            }
            else // Interface
            {
                switch (_currentStep)
                {
                    case 1:
                        TxtTitle.Text = "Pasta de Interfaces";
                        PnlInterfaceStep1.Visibility = Visibility.Visible;
                        BtnNext.Content = "Próximo ›";
                        break;
                    case 2:
                        TxtTitle.Text = "Pasta de Surfaces";
                        PnlInterfaceStep2.Visibility = Visibility.Visible;
                        BtnNext.Content = "Concluir"; // Agora é o último passo
                        break;
                }
            }

            UpdateNextButton();
        }

        private void UpdateNextButton()
        {
            if (_mode == EditorMode.Patcher)
            {
                BtnNext.IsEnabled = !string.IsNullOrEmpty(SkinFilePath) && File.Exists(SkinFilePath);
            }
            else
            {
                switch (_currentStep)
                {
                    case 1:
                        BtnNext.IsEnabled = !string.IsNullOrEmpty(InterfacesFolder) && Directory.Exists(InterfacesFolder);
                        break;
                    case 2:
                        BtnNext.IsEnabled = !string.IsNullOrEmpty(SurfacesFolder) && Directory.Exists(SurfacesFolder);
                        break;
                }
            }
        }

        private void BtnBrowseSkin_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Arquivos XML|*.xml",
                Title = "Selecione o skin.xml"
            };

            // Tenta usar último caminho salvo
            if (!string.IsNullOrEmpty(_config.SkinFilePath) && File.Exists(_config.SkinFilePath))
            {
                dlg.InitialDirectory = Path.GetDirectoryName(_config.SkinFilePath);
            }

            if (dlg.ShowDialog() == true)
            {
                SkinFilePath = dlg.FileName;
                TxtSkinPath.Text = SkinFilePath;

                // Auto-detecta pasta de imagens
                var imageFolder = Path.GetDirectoryName(SkinFilePath);
                TxtImageFolder.Text = $"✅ Pasta de imagens: {imageFolder}";

                UpdateNextButton();
            }
        }

        private void BtnBrowseInterfaces_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Selecione a pasta 'interfaces'";
                
                // Tenta usar último caminho salvo
                if (!string.IsNullOrEmpty(_config.InterfacesFolder) && Directory.Exists(_config.InterfacesFolder))
                {
                    dlg.SelectedPath = _config.InterfacesFolder;
                }

                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    InterfacesFolder = dlg.SelectedPath;
                    TxtInterfacesPath.Text = InterfacesFolder;

                    // Valida que tem XMLs
                    var xmlCount = Directory.GetFiles(InterfacesFolder, "*.xml", SearchOption.AllDirectories).Length;
                    if (xmlCount == 0)
                    {
                        MessageBox.Show("⚠️ Nenhum arquivo XML encontrado nesta pasta.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    UpdateNextButton();
                }
            }
        }

        private void BtnBrowseSurfaces_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Selecione a pasta 'surfaces'";
                
                // Tenta usar último caminho salvo
                if (!string.IsNullOrEmpty(_config.SurfacesFolder) && Directory.Exists(_config.SurfacesFolder))
                {
                    dlg.SelectedPath = _config.SurfacesFolder;
                }

                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    SurfacesFolder = dlg.SelectedPath;
                    TxtSurfacesPath.Text = SurfacesFolder;

                    // Valida que tem imagens
                    var imageCount = Directory.GetFiles(SurfacesFolder, "*.*", SearchOption.AllDirectories)
                        .Count(f => f.EndsWith(".dds", StringComparison.OrdinalIgnoreCase) ||
                                   f.EndsWith(".tga", StringComparison.OrdinalIgnoreCase) ||
                                   f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                   f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase));
                    
                    if (imageCount == 0)
                    {
                        MessageBox.Show("⚠️ Nenhuma imagem encontrada nesta pasta.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    UpdateNextButton();
                }
            }
        }

        private void LoadInterfacesList()
        {
            try
            {
                var xmlFiles = Directory.GetFiles(InterfacesFolder, "*.xml", SearchOption.AllDirectories)
                    .Select(f => Path.GetRelativePath(InterfacesFolder, f))
                    .OrderBy(f => f)
                    .ToList();

                LstInterfaces.ItemsSource = xmlFiles;
                TxtXmlCount.Text = $"📄 {xmlFiles.Count} arquivo(s) encontrado(s)";

                // Auto-seleciona último usado se existir
                if (!string.IsNullOrEmpty(_config.CurrentInterfaceFile))
                {
                    var match = xmlFiles.FirstOrDefault(f => f.Equals(_config.CurrentInterfaceFile, StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                    {
                        LstInterfaces.SelectedItem = match;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao listar arquivos: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LstInterfaces_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (LstInterfaces.SelectedItem is string selectedFile)
            {
                SelectedInterfaceFile = selectedFile;
                UpdateNextButton();
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_mode == EditorMode.Patcher || _currentStep == _totalSteps)
            {
                // Concluir
                DialogResult = true;
                Close();
            }
            else
            {
                // Próximo passo
                _currentStep++;
                ShowCurrentStep();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
