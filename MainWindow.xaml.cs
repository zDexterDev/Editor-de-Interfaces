global using Point = System.Windows.Point;
global using MouseEventArgs = System.Windows.Input.MouseEventArgs;
global using KeyEventArgs = System.Windows.Input.KeyEventArgs;
global using DragEventArgs = System.Windows.DragEventArgs;
global using Image = System.Windows.Controls.Image;
global using Application = System.Windows.Application;
global using Color = System.Windows.Media.Color;
global using Brushes = System.Windows.Media.Brushes;
global using TextBox = System.Windows.Controls.TextBox;
global using MessageBox = System.Windows.MessageBox;
global using Button = System.Windows.Controls.Button;
global using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
global using DataFormats = System.Windows.DataFormats;
global using DragDropEffects = System.Windows.DragDropEffects;
global using Cursors = System.Windows.Input.Cursors;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Shapes = System.Windows.Shapes;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Win32;
using PatcherEditor.Models;
using PatcherEditor.Commands;
using PatcherEditor.Services;
using PatcherEditor.Windows;

namespace PatcherEditor
{
    public partial class MainWindow : Window
    {
        private SkinConfig _currentSkin = new SkinConfig(); // Inicializa padrão para evitar nulos
        private string _skinPath = "";
        private string _imageRootPath = ""; // Seleção
        private ControlData? _selectedControl; 
        private List<ControlData> _selectedControls = new List<ControlData>(); // Multi-seleção
        private bool _isBackgroundSelected = false;
        private bool _isLoading = false;

        // Estado de Interação
        // Dragging
        private bool _isDragging = false;
        private Point _clickPosition;
        private Point _originalPos; // Posição original antes do drag (para desfazer)
        private Dictionary<ControlData, Point> _dragStartPositions = new Dictionary<ControlData, Point>();
        private FrameworkElement? _draggedElement;
        private bool _isInitialized = false; // Flag para evitar crash na inicialização
        
        // Estado de Drag do Background
        private bool _isDraggingBackground = false;
        private bool _isBackgroundMouseDown = false;
        private Point _backgroundClickPosition;
        private Thickness _originalBackgroundMargin;
        private const double BACKGROUND_DRAG_THRESHOLD = 3.0;
        
        // Estado de Resize
        private bool _isResizing = false;
        private string _resizeHandle = ""; // TopLeft, TopRight, BottomLeft, BottomRight
        private Point _resizeStartPos;
        private int _originalWidth;
        private int _originalHeight;
        private int _originalX;
        private int _originalY;
        
        // Sistema de Comandos (Undo/Redo)
        private EditorCommandManager _cmdManager = new EditorCommandManager();
        
        private const int GRID_SIZE = 10;

        // Configuração do Editor
        private EditorMode _currentMode;
        private EditorConfig _config;
        
        // Interface Mode
        private string _interfacesFolder = "";
        private string _surfacesFolder = "";
        private List<string> _allInterfaceFiles = new List<string>();
        private List<string> _filteredInterfaceFiles = new List<string>();
        private Services.IFileFormat? _currentFormat; // Formato do arquivo carregado
        private readonly Dictionary<string, string?> _imagePathCache = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        private readonly System.Windows.Threading.DispatcherTimer _xmlPreviewTimer = new System.Windows.Threading.DispatcherTimer();
        private bool _isApplyingXmlEditorPreview = false;
        private GridLength _lastXmlColumnWidth = new GridLength(420);
        private GridLength _lastPropertiesRowHeight = new GridLength(260);
        private bool _isXmlPanelVisible = true;
        private bool _isPropertiesPanelVisible = true;
        private bool _isApplyingLanguage = false;

        private readonly Dictionary<string, Dictionary<string, string>> _uiTexts = new(StringComparer.OrdinalIgnoreCase)
        {
            ["pt"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["title_patcher"] = "Editor Universal - Modo Patcher",
                ["title_interface"] = "Editor Universal - Modo Interface",
                ["tab_explorer"] = "EXPLORADOR",
                ["tab_files"] = "ARQUIVOS",
                ["tab_library"] = "BIBLIOTECA",
                ["tab_interfaces"] = "INTERFACES",
                ["workspace_title"] = "Lunar Interface Studio",
                ["mode_patcher"] = "MODO PATCHER",
                ["mode_interface"] = "MODO INTERFACE",
                ["btn_save"] = "💾 Salvar",
                ["btn_save_project"] = "📌 Salvar Projeto",
                ["btn_undo"] = "↩ Desfazer",
                ["btn_redo"] = "↪ Refazer",
                ["btn_reload"] = "🔃 Recarregar",
                ["btn_export"] = "⬆ Exp",
                ["btn_import"] = "⬇ Imp",
                ["btn_help"] = "❓ Ajuda",
                ["btn_hide_props"] = "Ocultar Propriedades",
                ["btn_show_props"] = "Mostrar Propriedades",
                ["btn_hide_xml"] = "Ocultar XML",
                ["btn_show_xml"] = "Mostrar XML",
                ["chk_show_grid"] = "Mostrar Grade",
                ["chk_snap_grid"] = "Grudar na Grade",
                ["chk_safe_mode"] = "🛡️ Modo Seguro",
                ["chk_label_box"] = "Label sem caixa",
                ["lbl_state"] = "Estado:",
                ["state_normal"] = "Normal (Padrão)",
                ["state_hover"] = "Hover (Mouse)",
                ["state_pressed"] = "Pressed (Clique)",
                ["lbl_language"] = "Idioma:",
                ["btn_theme_dark"] = "🌙 Escuro",
                ["btn_theme_light"] = "☀ Claro",
                ["status_ready"] = "Pronto",
                ["status_bg_selected"] = "🖼️ Background selecionado",
                ["status_bg_drag"] = "🖼️ Movendo background: X={0:F0}, Y={1:F0}",
                ["status_bg_positioned"] = "🖼️ Background posicionado",
                ["status_centered"] = "Visualização centralizada",
                ["dialog_project_title"] = "Salvar Projeto",
                ["dialog_project_name"] = "Nome do projeto:",
                ["dialog_cancel"] = "Cancelar",
                ["dialog_save"] = "Salvar"
            },
            ["en"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["title_patcher"] = "Universal Editor - Patcher Mode",
                ["title_interface"] = "Universal Editor - Interface Mode",
                ["tab_explorer"] = "EXPLORER",
                ["tab_files"] = "FILES",
                ["tab_library"] = "LIBRARY",
                ["tab_interfaces"] = "INTERFACES",
                ["workspace_title"] = "Lunar Interface Studio",
                ["mode_patcher"] = "PATCHER MODE",
                ["mode_interface"] = "INTERFACE MODE",
                ["btn_save"] = "💾 Save",
                ["btn_save_project"] = "📌 Save Project",
                ["btn_undo"] = "↩ Undo",
                ["btn_redo"] = "↪ Redo",
                ["btn_reload"] = "🔃 Reload",
                ["btn_export"] = "⬆ Exp",
                ["btn_import"] = "⬇ Imp",
                ["btn_help"] = "❓ Help",
                ["btn_hide_props"] = "Hide Properties",
                ["btn_show_props"] = "Show Properties",
                ["btn_hide_xml"] = "Hide XML",
                ["btn_show_xml"] = "Show XML",
                ["chk_show_grid"] = "Show Grid",
                ["chk_snap_grid"] = "Snap to Grid",
                ["chk_safe_mode"] = "🛡️ Safe Mode",
                ["chk_label_box"] = "Label without box",
                ["lbl_state"] = "State:",
                ["state_normal"] = "Normal (Default)",
                ["state_hover"] = "Hover (Mouse)",
                ["state_pressed"] = "Pressed (Click)",
                ["lbl_language"] = "Language:",
                ["btn_theme_dark"] = "🌙 Dark",
                ["btn_theme_light"] = "☀ Light",
                ["status_ready"] = "Ready",
                ["status_bg_selected"] = "🖼️ Background selected",
                ["status_bg_drag"] = "🖼️ Moving background: X={0:F0}, Y={1:F0}",
                ["status_bg_positioned"] = "🖼️ Background positioned",
                ["status_centered"] = "View centered",
                ["dialog_project_title"] = "Save Project",
                ["dialog_project_name"] = "Project name:",
                ["dialog_cancel"] = "Cancel",
                ["dialog_save"] = "Save"
            },
            ["ru"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["title_patcher"] = "Universal Editor - Режим патчера",
                ["title_interface"] = "Universal Editor - Режим интерфейса",
                ["tab_explorer"] = "ПРОВОДНИК",
                ["tab_files"] = "ФАЙЛЫ",
                ["tab_library"] = "БИБЛИОТЕКА",
                ["tab_interfaces"] = "ИНТЕРФЕЙСЫ",
                ["workspace_title"] = "Lunar Interface Studio",
                ["mode_patcher"] = "РЕЖИМ ПАТЧЕРА",
                ["mode_interface"] = "РЕЖИМ ИНТЕРФЕЙСА",
                ["btn_save"] = "💾 Сохранить",
                ["btn_save_project"] = "📌 Сохранить проект",
                ["btn_undo"] = "↩ Отменить",
                ["btn_redo"] = "↪ Повторить",
                ["btn_reload"] = "🔃 Перезагрузить",
                ["btn_export"] = "⬆ Эксп",
                ["btn_import"] = "⬇ Имп",
                ["btn_help"] = "❓ Помощь",
                ["btn_hide_props"] = "Скрыть свойства",
                ["btn_show_props"] = "Показать свойства",
                ["btn_hide_xml"] = "Скрыть XML",
                ["btn_show_xml"] = "Показать XML",
                ["chk_show_grid"] = "Показать сетку",
                ["chk_snap_grid"] = "Привязка к сетке",
                ["chk_safe_mode"] = "🛡️ Безопасный режим",
                ["chk_label_box"] = "Label без рамки",
                ["lbl_state"] = "Состояние:",
                ["state_normal"] = "Обычное",
                ["state_hover"] = "Наведение",
                ["state_pressed"] = "Нажатие",
                ["lbl_language"] = "Язык:",
                ["btn_theme_dark"] = "🌙 Тёмная",
                ["btn_theme_light"] = "☀ Светлая",
                ["status_ready"] = "Готово",
                ["status_bg_selected"] = "🖼️ Фон выбран",
                ["status_bg_drag"] = "🖼️ Перемещение фона: X={0:F0}, Y={1:F0}",
                ["status_bg_positioned"] = "🖼️ Фон установлен",
                ["status_centered"] = "Вид по центру",
                ["dialog_project_title"] = "Сохранить проект",
                ["dialog_project_name"] = "Имя проекта:",
                ["dialog_cancel"] = "Отмена",
                ["dialog_save"] = "Сохранить"
            }
        };

        public MainWindow(EditorMode mode, RecentProject? recentProject, EditorConfig config,
                         string skinFilePath, string interfacesFolder, string surfacesFolder, string selectedInterfaceFile)
        {
            try
            {
                _currentMode = mode;
                _config = config;
                
                // Configura caminhos baseado no modo ANTES de InitializeComponent
                if (mode == EditorMode.Patcher)
                {
                    _skinPath = skinFilePath;
                    _imageRootPath = Path.GetDirectoryName(_skinPath) ?? "";
                }
                else
                {
                    // Modo Interface
                    _interfacesFolder = interfacesFolder;
                    _surfacesFolder = surfacesFolder;
                    _imageRootPath = surfacesFolder;
                }
                
                InitializeComponent();
                
                _isInitialized = true;
                
                _xmlPreviewTimer.Interval = TimeSpan.FromMilliseconds(350);
                _xmlPreviewTimer.Tick += XmlPreviewTimer_Tick;

                // Atualiza título da janela
                this.Title = mode == EditorMode.Patcher 
                    ? T("title_patcher")
                    : T("title_interface");

                this.Loaded += MainWindow_Loaded;

                // Configurações específicas do modo Interface
                if (mode == EditorMode.Interface)
                {
                    // Mostra tab de interfaces
                    TabInterfaces.Visibility = Visibility.Visible;
                    
                    // Carrega lista de XMLs
                    LoadInterfaceFiles();
                }

                // Salva projeto recente
                SaveAsRecentProject(mode, skinFilePath, interfacesFolder, surfacesFolder, selectedInterfaceFile);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERRO no construtor MainWindow:\n\n{ex.GetType().Name}\n{ex.Message}\n\nStack:\n{ex.StackTrace}", 
                               "ERRO no Construtor", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        private string NormalizeLanguage(string? language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return "pt";

            var code = language.Trim().ToLowerInvariant();
            return code is "pt" or "en" or "ru" ? code : "pt";
        }

        private string T(string key)
        {
            var lang = NormalizeLanguage(_config.UiLanguage);
            if (_uiTexts.TryGetValue(lang, out var translations) && translations.TryGetValue(key, out var value))
                return value;

            if (_uiTexts["pt"].TryGetValue(key, out var fallback))
                return fallback;

            return key;
        }

        private System.Windows.Media.Brush ThemeBrush(string key, System.Windows.Media.Brush fallback)
        {
            return Application.Current.Resources[key] as System.Windows.Media.Brush ?? fallback;
        }

        private void InitializeLanguageSelector()
        {
            var lang = NormalizeLanguage(_config.UiLanguage);
            _config.UiLanguage = lang;

            _isApplyingLanguage = true;
            foreach (var item in CmbLanguage.Items.OfType<ComboBoxItem>())
            {
                item.IsSelected = string.Equals(item.Tag as string, lang, StringComparison.OrdinalIgnoreCase);
            }
            _isApplyingLanguage = false;

            ApplyUiLanguage(lang, false);
        }

        private void ApplyUiLanguage(string language, bool persist)
        {
            _config.UiLanguage = NormalizeLanguage(language);

            Title = _currentMode == EditorMode.Patcher ? T("title_patcher") : T("title_interface");
            TabExplorer.Header = T("tab_explorer");
            TabFiles.Header = T("tab_files");
            TabLibrary.Header = T("tab_library");
            TabInterfaces.Header = T("tab_interfaces");

            BtnSaveMain.Content = T("btn_save");
            BtnSaveProjectMain.Content = T("btn_save_project");
            BtnUndoMain.Content = T("btn_undo");
            BtnRedoMain.Content = T("btn_redo");
            BtnReloadMain.Content = T("btn_reload");
            BtnExportMain.Content = T("btn_export");
            BtnImportMain.Content = T("btn_import");
            BtnHelpMain.Content = T("btn_help");
            BtnTogglePropsPanel.Content = _isPropertiesPanelVisible ? T("btn_hide_props") : T("btn_show_props");
            BtnToggleXmlPanel.Content = _isXmlPanelVisible ? T("btn_hide_xml") : T("btn_show_xml");
            ChkShowGrid.Content = T("chk_show_grid");
            ChkSnapping.Content = T("chk_snap_grid");
            ChkDesignerSafe.Content = T("chk_safe_mode");
            ChkLabelNoBox.Content = T("chk_label_box");
            LblState.Content = T("lbl_state");
            LblLanguage.Content = T("lbl_language");

            if (CmbState.Items.Count >= 3)
            {
                if (CmbState.Items[0] is ComboBoxItem normal) normal.Content = T("state_normal");
                if (CmbState.Items[1] is ComboBoxItem hover) hover.Content = T("state_hover");
                if (CmbState.Items[2] is ComboBoxItem pressed) pressed.Content = T("state_pressed");
            }

            if (TxtStatus.Text == "Ready" || TxtStatus.Text == "Pronto" || TxtStatus.Text == "Готово")
            {
                TxtStatus.Text = T("status_ready");
            }

            if (persist)
            {
                ConfigService.Save(_config);
            }
        }

        private void SaveAsRecentProject(EditorMode mode, string skinPath, string interfacesFolder, 
                                         string surfacesFolder, string selectedInterface, string? customProjectName = null)
        {
            var project = new RecentProject
            {
                Mode = mode,
                LastOpened = DateTime.Now
            };

            if (mode == EditorMode.Patcher)
            {
                project.Name = string.IsNullOrWhiteSpace(customProjectName)
                    ? ResolveProjectName(EditorMode.Patcher, skinPath, interfacesFolder, selectedInterface)
                    : customProjectName;
                project.SkinFilePath = skinPath;
            }
            else
            {
                project.Name = string.IsNullOrWhiteSpace(customProjectName)
                    ? ResolveProjectName(EditorMode.Interface, skinPath, interfacesFolder, selectedInterface)
                    : customProjectName;
                project.InterfacesFolder = interfacesFolder;
                project.SurfacesFolder = surfacesFolder;
                project.LastInterfaceFile = selectedInterface;
            }

            ConfigService.AddRecentProject(_config, project);
        }

        private static string ResolveProjectName(EditorMode mode, string skinPath, string interfacesFolder, string selectedInterface)
        {
            if (mode == EditorMode.Patcher)
            {
                var name = Path.GetFileNameWithoutExtension(skinPath);
                return string.IsNullOrWhiteSpace(name) ? "Projeto Patcher" : name;
            }

            var interfaceName = Path.GetFileNameWithoutExtension(selectedInterface);
            if (!string.IsNullOrWhiteSpace(interfaceName))
            {
                return interfaceName;
            }

            var folderName = Path.GetFileName(interfacesFolder);
            return string.IsNullOrWhiteSpace(folderName) ? "Projeto Interface" : folderName;
        }

        private void SaveCurrentProjectSnapshot(string? customProjectName = null)
        {
            if (_currentMode == EditorMode.Patcher)
            {
                SaveAsRecentProject(EditorMode.Patcher, _skinPath, "", "", "", customProjectName);
            }
            else
            {
                SaveAsRecentProject(EditorMode.Interface, "", _interfacesFolder, _surfacesFolder, _config.CurrentInterfaceFile ?? "", customProjectName);
            }
        }
        
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeLanguageSelector();

            // Inicializa lista de templates
            CmbTemplates.ItemsSource = Services.ControlTemplateService.GetAvailableTemplates();
            CmbTemplates.SelectedIndex = 0;
            _lastXmlColumnWidth = XmlColumn.Width;
            _lastPropertiesRowHeight = BottomPropsRow.Height;

            if (_currentMode == EditorMode.Patcher)
            {
                // Modo Patcher: precisa de skin.xml
                if (string.IsNullOrEmpty(_skinPath) || !File.Exists(_skinPath))
                {
                    var dlg = new OpenFileDialog { Filter = "Arquivos XML|*.xml", Title = "Localizar skin.xml" };
                    if (dlg.ShowDialog() == true) 
                    {
                        _skinPath = dlg.FileName;
                        _imageRootPath = Path.GetDirectoryName(_skinPath) ?? "";
                    }
                    else
                    {
                        MessageBox.Show("⚠️ Nenhum skin.xml selecionado. O editor será fechado.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Application.Current.Shutdown();
                        return;
                    }
                }
                else
                {
                    // Usa a pasta do skin.xml como raiz
                    _imageRootPath = Path.GetDirectoryName(_skinPath) ?? "";
                }
                
                TxtImageRoot.Text = _imageRootPath;
                LoadSkin();
                TxtStatus.Text = $"✅ Patcher carregado - Pasta: {_imageRootPath}";
            }
            else
            {
                // Modo Interface: já tem as pastas configuradas
                TxtImageRoot.Text = _surfacesFolder;
                LoadAssets();
                TxtStatus.Text = $"✅ Interface Mode - {_allInterfaceFiles.Count} arquivo(s) XML disponível(is)";
            }
        }

        private void LoadSkin()
        {
            try
            {
                // 1. Detecta formato
                var detector = new Services.FormatDetector();
                _currentFormat = detector.Detect(_skinPath);
                
                if (_currentFormat == null)
                {
                     // Tenta fallback para XML padrão se não detectado
                     try 
                     {
                        var serializer = new XmlSerializer(typeof(SkinConfig));
                        using (var stream = new FileStream(_skinPath, FileMode.Open))
                        {
                            _currentSkin = (SkinConfig)serializer.Deserialize(stream) ?? new SkinConfig();
                        }
                     }
                     catch
                     {
                        MessageBox.Show("Formato de arquivo não reconhecido e falha no carregamento padrão.");
                        return;
                     }
                }
                else
                {
                    // 2. Carrega documento genérico
                    var doc = _currentFormat.Load(_skinPath);
                    
                    // 3. Mapeia para modelo atual (bridge temporária)
                    if (doc.OriginalModel is SkinConfig skin)
                    {
                         _currentSkin = skin;
                    }
                    else
                    {
                         // Constrói SkinConfig a partir do documento (para PW UI, etc)
                         _currentSkin = new SkinConfig
                         {
                             Config = new ConfigData { WindowWidth = doc.Width, WindowHeight = doc.Height },
                             Background = doc.Background,
                             Controls = doc.Controls
                         };
                    }
                }
                
                // Reinicia pilhas de comandos ao carregar novo arquivo
                _cmdManager = new EditorCommandManager();
                UpdateUndoRedoButtons();
                ClearImageResolutionCache();
                
                LoadAssets(); // Carrega imagens na aba de Assets

                RefreshUI();
                TxtStatus.Text = $"Carregado: {_skinPath} ({_currentFormat?.Name ?? "Padrão"})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar skin: {ex.Message}");
            }
        }
        
        private async void LoadAssets()
        {
            try
            {
                PnlAssets.Children.Clear();
                ClearImageResolutionCache();
                if (string.IsNullOrEmpty(_imageRootPath) || !Directory.Exists(_imageRootPath)) return;
                
                TxtStatus.Text = "⏳ Buscando arquivos...";
                
                // Executa busca em thread separada
                var allFiles = await Task.Run(() => 
                {
                    try 
                    {
                        return Directory.GetFiles(_imageRootPath, "*.*", SearchOption.AllDirectories)
                            .Where(s => 
                                s.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || 
                                s.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                s.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) ||
                                s.EndsWith(".tga", StringComparison.OrdinalIgnoreCase) ||
                                s.EndsWith(".dds", StringComparison.OrdinalIgnoreCase) ||
                                s.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                            .OrderBy(f => f) // Opcional: ordenar
                            .Take(2000)      // Limite de segurança para performance (WrapPanel não aguenta infinitos itens)
                            .ToList();
                    }
                    catch 
                    {
                        return new List<string>();
                    }
                });

                TxtStatus.Text = $"⏳ Carregando {allFiles.Count} assets...";
                
                // Processa em batches para não travar a UI
                int batchSize = 20;
                int count = 0;
                
                foreach (var file in allFiles)
                {
                    await Task.Run(async () => 
                    {
                        // Prepara o componente na thread de UI (necessário para WPF controls)
                        await Application.Current.Dispatcher.InvokeAsync(() => 
                        {
                            CreateAssetItem(file);
                        }, System.Windows.Threading.DispatcherPriority.Background);
                    });

                    count++;
                    // A cada X itens, atualiza status e deixa a UI respirar um pouco se necessário
                    if (count % batchSize == 0)
                    {
                         TxtStatus.Text = $"⏳ Carregando assets: {count}/{allFiles.Count}";
                         await Task.Delay(5); // Pequena pausa para manter responsividade
                    }
                }
                
                TxtStatus.Text = $"✅ {PnlAssets.Children.Count} assets carregados (Limite: 2000)";
            }
            catch (Exception ex) 
            {
                 TxtStatus.Text = $"❌ Erro ao carregar assets: {ex.Message}";
            }
        }

        private void CreateAssetItem(string file)
        {
            var fileName = Path.GetFileName(file);
            var isXml = file.EndsWith(".xml", StringComparison.OrdinalIgnoreCase);
            
            var border = new Border 
            { 
                Width = 70, Height = 70, Margin = new Thickness(5), 
                BorderBrush = isXml ? Brushes.Orange : Brushes.Gray, 
                BorderThickness = new Thickness(1),
                Background = isXml ? new SolidColorBrush(Color.FromArgb(50, 255, 165, 0)) : Brushes.Black,
                ToolTip = fileName, 
                Tag = file 
            };
            
            if (isXml)
            {
                var textBlock = new TextBlock 
                { 
                    Text = "📄", FontSize = 24, 
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    Foreground = Brushes.Orange
                };
                border.Child = textBlock;
            }
            else
            {
                try 
                {
                    // Tenta carregar imagem (ImageLoaderService já trata exceções)
                    var imgSource = Services.ImageLoaderService.Load(file);
                    if (imgSource != null)
                    {
                        var img = new Image { Source = imgSource, Stretch = Stretch.Uniform };
                        border.Child = img;
                    }
                    else
                    {
                         // Fallback visual silencioso
                         border.Child = new TextBlock { Text = "⚠️", Foreground = Brushes.Gray, HorizontalAlignment = System.Windows.HorizontalAlignment.Center, VerticalAlignment = System.Windows.VerticalAlignment.Center };
                    }
                }
                catch
                {
                    border.Child = new TextBlock { Text = "❌", Foreground = Brushes.Red, HorizontalAlignment = System.Windows.HorizontalAlignment.Center, VerticalAlignment = System.Windows.VerticalAlignment.Center };
                }
            }
            
            border.MouseMove += Asset_MouseMove;
            PnlAssets.Children.Add(border);
        }

        private void Asset_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is Border border)
            {
                var filePath = border.Tag as string;
                if (filePath != null)
                {
                    // Usa DataObject explícito para garantir compatibilidade
                    var dataObj = new System.Windows.DataObject(System.Windows.DataFormats.StringFormat, filePath);
                    DragDrop.DoDragDrop(border, dataObj, DragDropEffects.Copy);
                }
            }
        }

        private void CmbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isApplyingLanguage)
                return;

            if (CmbLanguage.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is string lang)
            {
                ApplyUiLanguage(lang, true);
            }
        }

        private static string NormalizeAssetPath(string path)
        {
            return (path ?? string.Empty).Trim().Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        }

        private void ClearImageResolutionCache()
        {
            _imagePathCache.Clear();
        }

        private string? ResolveImagePath(string relativeOrAbsolutePath)
        {
            if (string.IsNullOrWhiteSpace(relativeOrAbsolutePath))
            {
                return null;
            }

            var normalized = NormalizeAssetPath(relativeOrAbsolutePath);
            if (_imagePathCache.TryGetValue(normalized, out var cached))
            {
                return cached;
            }

            string? resolved = null;

            if (Path.IsPathRooted(normalized) && File.Exists(normalized))
            {
                resolved = normalized;
            }
            else if (File.Exists(normalized))
            {
                resolved = Path.GetFullPath(normalized);
            }
            else
            {
                var candidates = new List<string>();

                if (!string.IsNullOrEmpty(_imageRootPath))
                {
                    candidates.Add(Path.Combine(_imageRootPath, normalized));
                }

                if (!string.IsNullOrEmpty(_surfacesFolder))
                {
                    candidates.Add(Path.Combine(_surfacesFolder, normalized));
                }
                if (!string.IsNullOrEmpty(_interfacesFolder))
                {
                    candidates.Add(Path.Combine(_interfacesFolder, normalized));

                    if (!string.IsNullOrEmpty(_config.CurrentInterfaceFile))
                    {
                        var currentInterfaceDir = Path.GetDirectoryName(Path.Combine(_interfacesFolder, _config.CurrentInterfaceFile));
                        if (!string.IsNullOrEmpty(currentInterfaceDir))
                        {
                            candidates.Add(Path.Combine(currentInterfaceDir, normalized));
                        }
                    }
                }

                if (normalized.StartsWith("surfaces" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    var withoutPrefix = normalized.Substring(("surfaces" + Path.DirectorySeparatorChar).Length);
                    if (!string.IsNullOrEmpty(_imageRootPath))
                    {
                        candidates.Add(Path.Combine(_imageRootPath, withoutPrefix));
                    }
                    if (!string.IsNullOrEmpty(_surfacesFolder))
                    {
                        candidates.Add(Path.Combine(_surfacesFolder, withoutPrefix));
                    }
                }

                foreach (var candidate in candidates)
                {
                    if (File.Exists(candidate))
                    {
                        resolved = candidate;
                        break;
                    }
                }

                if (resolved == null && !string.IsNullOrEmpty(_imageRootPath))
                {
                    try
                    {
                        var byName = Directory.EnumerateFiles(_imageRootPath, Path.GetFileName(normalized), SearchOption.AllDirectories).FirstOrDefault();
                        if (!string.IsNullOrEmpty(byName))
                        {
                            resolved = byName;
                        }
                    }
                    catch
                    {
                    }
                }

                if (resolved == null && !string.IsNullOrEmpty(_surfacesFolder))
                {
                    try
                    {
                        var byName = Directory.EnumerateFiles(_surfacesFolder, Path.GetFileName(normalized), SearchOption.AllDirectories).FirstOrDefault();
                        if (!string.IsNullOrEmpty(byName))
                        {
                            resolved = byName;
                        }
                    }
                    catch
                    {
                    }
                }

                if (resolved == null && !string.IsNullOrEmpty(_interfacesFolder))
                {
                    try
                    {
                        var byName = Directory.EnumerateFiles(_interfacesFolder, Path.GetFileName(normalized), SearchOption.AllDirectories).FirstOrDefault();
                        if (!string.IsNullOrEmpty(byName))
                        {
                            resolved = byName;
                        }
                    }
                    catch
                    {
                    }
                }
            }

            _imagePathCache[normalized] = resolved;
            return resolved;
        }

        private string GetRelativeImagePath(string absolutePath)
        {
            if (string.IsNullOrWhiteSpace(absolutePath))
            {
                return "";
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(_imageRootPath) &&
                    absolutePath.StartsWith(_imageRootPath, StringComparison.OrdinalIgnoreCase))
                {
                    return NormalizeAssetPath(Path.GetRelativePath(_imageRootPath, absolutePath));
                }

                if (!string.IsNullOrWhiteSpace(_surfacesFolder) &&
                    absolutePath.StartsWith(_surfacesFolder, StringComparison.OrdinalIgnoreCase))
                {
                    return NormalizeAssetPath(Path.GetRelativePath(_surfacesFolder, absolutePath));
                }
            }
            catch
            {
            }

            return absolutePath;
        }
        
        // --- Lógica Principal ---
        
         private void RefreshUI()
        {
            if (!_isInitialized || _currentSkin == null) return;
            
            
            _isLoading = true;

            // Configuração Global
            PropWinWidth.Text = _currentSkin.Config.WindowWidth.ToString();
            PropWinHeight.Text = _currentSkin.Config.WindowHeight.ToString();
            PropBackground.Text = _currentSkin.Background;

            // Tamanho do Frame do Patcher
            PatcherFrame.Width = _currentSkin.Config.WindowWidth;
            PatcherFrame.Height = _currentSkin.Config.WindowHeight;

            // Imagem de Fundo
            LoadBackgroundImage();

            // Lista Lateral (TreeView)
            TvControls.ItemsSource = null;
            TvControls.ItemsSource = _currentSkin.Controls;

            // Canvas (Área de Desenho)
            MainCanvas.Children.Clear();
            
            // Grid Overlay Toggle
            if (GridOverlay != null)
                GridOverlay.Visibility = (ChkShowGrid.IsChecked == true) ? Visibility.Visible : Visibility.Collapsed;

            foreach (var ctrl in _currentSkin.Controls)
            {
                if (!ctrl.IsVisible) continue; // Skip invisible controls

                var border = new Border
                {
                    Width = ctrl.Width,
                    Height = ctrl.Height,
                    BorderBrush = Brushes.Transparent,
                    BorderThickness = new Thickness(1),
                    Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)), // Alvo de clique quase invisível
                    Tag = ctrl,
                    Cursor = Cursors.Hand
                };
                
                // Verificação de Validação visual (Borda Vermelha se inválido)
                bool isError = Services.ValidationService.IsOutOfBounds(ctrl, _currentSkin.Config.WindowWidth, _currentSkin.Config.WindowHeight);
                
                // --- DEBUG INFO ---
                // Mostra dimensões reais do XML vs visual para debug
                border.ToolTip = $"Name: {ctrl.Name}\nXML: {ctrl.Width}x{ctrl.Height}\nPos: {ctrl.X},{ctrl.Y}";
                border.SnapsToDevicePixels = true; // Evita blur
                
                // Determina qual imagem mostrar baseada no estado selecionado
                string targetImage = ctrl.ImageNormal;
                if (CmbState != null)
                {
                    if (CmbState.SelectedIndex == 1) targetImage = ctrl.ImageHover;
                    else if (CmbState.SelectedIndex == 2) targetImage = ctrl.ImagePressed;
                }

                // Conteúdo (Imagem) com melhor diferenciação visual
                if (!string.IsNullOrEmpty(targetImage))
                {
                    var imgPath = ResolveImagePath(targetImage);
                    if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                    {
                        try
                        {
                            // Usa o mesmo loader robusto do fundo (suporte a DDS/TGA via Pfim)
                            var imageSource = Services.ImageLoaderService.Load(imgPath);
                            if (imageSource == null)
                            {
                                throw new InvalidOperationException("Falha ao decodificar imagem");
                            }
                            border.Background = new ImageBrush(imageSource) { Stretch = Stretch.Fill };
                            
                            // Adiciona uma borda sutil para diferenciar do background
                            border.BorderBrush = new SolidColorBrush(Color.FromArgb(100, 0, 255, 255));
                            border.BorderThickness = new Thickness(1);
                        }
                        catch
                        {
                            // Erro ao carregar imagem: visual sutil para nao "pintar" toda a tela
                            border.Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
                            border.BorderBrush = Brushes.OrangeRed;
                            border.BorderThickness = new Thickness(1.5);
                            isError = true;
                        }
                    }
                    else {
                        // Imagem nao encontrada: apenas borda, sem overlay forte
                        border.Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
                        border.BorderBrush = Brushes.Orange;
                        border.BorderThickness = new Thickness(1.5);
                        
                        // Adiciona texto indicativo
                        var textBlock = new TextBlock
                        {
                            Text = $"❌\n{Path.GetFileName(targetImage)}",
                            Foreground = Brushes.White,
                            FontSize = 10,
                            TextAlignment = TextAlignment.Center,
                            VerticalAlignment = System.Windows.VerticalAlignment.Center,
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                            TextWrapping = TextWrapping.Wrap
                        };
                        border.Child = textBlock;
                        isError = true;
                    }
                }
                else
                {
                     if (CmbState != null && CmbState.SelectedIndex > 0)
                     {
                         // Estado vazio (sem hover/pressed definido) -> Transparente com borda tracejada
                         border.Background = new SolidColorBrush(Color.FromArgb(30, 255, 255, 0)); // Amarelo transparente
                         border.BorderBrush = Brushes.Yellow;
                         border.BorderThickness = new Thickness(1);
                         border.Opacity = 0.7;
                     }
                     else
                     {
                         bool isLabelLike = string.Equals(ctrl.ControlType, "LABEL", StringComparison.OrdinalIgnoreCase) ||
                                            ctrl.Name.StartsWith("Lbl_", StringComparison.OrdinalIgnoreCase);
                         if (isLabelLike)
                         {
                             if (ChkLabelNoBox?.IsChecked == true)
                             {
                                 // Mantém hit-test sem caixa visual
                                 border.Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
                                 border.BorderBrush = Brushes.Transparent;
                                 border.BorderThickness = new Thickness(0);
                             }
                             else
                             {
                                 // Labels com visual mais suave para não poluir o layout
                                 border.Background = new SolidColorBrush(Color.FromArgb(45, 255, 210, 120));
                                 border.BorderBrush = new SolidColorBrush(Color.FromArgb(220, 255, 196, 80));
                                 border.BorderThickness = new Thickness(1.5);
                             }
                         }
                         else
                         {
                             border.Background = new SolidColorBrush(Color.FromArgb(80, 0, 255, 255));
                             border.BorderBrush = Brushes.Cyan;
                             border.BorderThickness = new Thickness(2);
                         }
                         
                         // Adiciona nome do controle
                         var textBlock = new TextBlock
                         {
                             Text = string.IsNullOrWhiteSpace(ctrl.Text) ? ctrl.Name : ctrl.Text,
                             Foreground = isLabelLike ? new SolidColorBrush(Color.FromArgb(255, 255, 248, 220)) : Brushes.White,
                             FontSize = 12,
                             FontWeight = FontWeights.Bold,
                             TextAlignment = TextAlignment.Center,
                             VerticalAlignment = VerticalAlignment.Center,
                             HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                         };
                         border.Child = textBlock;
                     }
                }
                
                if (isError)
                {
                    border.BorderBrush = Brushes.OrangeRed;
                    border.BorderThickness = new Thickness(1.5);
                    border.ToolTip = $"ERRO: Controle inválido ou imagem faltando\n{border.ToolTip}";
                }

                Canvas.SetLeft(border, ctrl.X);
                Canvas.SetTop(border, ctrl.Y);
                
                MainCanvas.Children.Add(border);
            }

            // Restaura visual da seleção
            UpdateSelectionVisual();

            // Em modo Patcher, o modelo gera o XML automaticamente.
            // Em modo Interface, o XML é a fonte de verdade para não sobrescrever o que o usuário digita.
            if (_currentMode == EditorMode.Patcher && !_isApplyingXmlEditorPreview)
            {
                UpdateXmlFromModel();
            }

            _isLoading = false;
            TxtStatus.Text = $"✅ UI Atualizada: {_currentSkin.Controls.Count} controles carregados.";
        }

        private void UpdateXmlFromModel()
        {
            if (_isUpdatingXmlFromCode) return;
            
            try 
            {
                // Gera um XML simplificado baseado no modelo atual
                // Preserva o header original se possível ou usa um padrão
                var doc = new XElement("DIALOG",
                    new XAttribute("Name", "Win_Main"),
                    new XAttribute("w", _currentSkin.Config.WindowWidth),
                    new XAttribute("h", _currentSkin.Config.WindowHeight)
                );

                foreach (var ctrl in _currentSkin.Controls)
                {
                    var el = new XElement("STILLIMAGEBUTTON",
                        new XAttribute("Name", ctrl.Name),
                        new XAttribute("x", ctrl.X),
                        new XAttribute("y", ctrl.Y),
                        new XAttribute("w", ctrl.Width),
                        new XAttribute("h", ctrl.Height)
                    );
                    
                    if (!string.IsNullOrEmpty(ctrl.ImageNormal)) el.Add(new XAttribute("image", ctrl.ImageNormal));
                    if (!string.IsNullOrWhiteSpace(ctrl.Text)) el.Add(new XAttribute("text", ctrl.Text));
                    
                    doc.Add(el);
                }

                _isUpdatingXmlFromCode = true;
                TxtXmlEditor.Text = doc.ToString();
                _isUpdatingXmlFromCode = false;
            }
            catch 
            {
                // Ignora falhas na geração automática
            }
        }

        // Pool de retângulos de seleção para evitar alocação excessiva
        private List<System.Windows.Shapes.Rectangle> _selectionRectPool = new List<System.Windows.Shapes.Rectangle>();
        
        private void UpdateSelectionVisual()
        {
            // Oculta caixa de seleção antiga (single)
            SelectionBox.Visibility = Visibility.Collapsed;
            BackgroundSelectionBox.Visibility = Visibility.Collapsed;
            
            // Remove retângulos de seleção do canvas (apenas os do pool)
            foreach(var rect in _selectionRectPool)
            {
                MainCanvas.Children.Remove(rect);
            }
            
            if (_isBackgroundSelected)
            {
                // Mostra seleção do background
                if (ImgBackground.Source != null)
                {
                    BackgroundSelectionBox.Width = ImgBackground.ActualWidth > 0 ? ImgBackground.ActualWidth : 200;
                    BackgroundSelectionBox.Height = ImgBackground.ActualHeight > 0 ? ImgBackground.ActualHeight : 150;
                    Canvas.SetLeft(BackgroundSelectionBox, ImgBackground.Margin.Left);
                    Canvas.SetTop(BackgroundSelectionBox, ImgBackground.Margin.Top);
                    BackgroundSelectionBox.Visibility = Visibility.Visible;
                }
            }
            else if (_selectedControls.Count > 0)
            {
                // Garante que o pool tem tamanho suficiente
                while (_selectionRectPool.Count < _selectedControls.Count)
                {
                    var r = new System.Windows.Shapes.Rectangle
                    {
                        Stroke = Brushes.Cyan,
                        StrokeThickness = 2,
                        StrokeDashArray = new DoubleCollection { 4, 2 },
                        Fill = Brushes.Transparent,
                        IsHitTestVisible = false // Importante para não bloquear cliques
                    };
                    _selectionRectPool.Add(r);
                }
                
                // Posiciona e mostra retângulos
                for (int i = 0; i < _selectedControls.Count; i++)
                {
                    var ctrl = _selectedControls[i];
                    var rect = _selectionRectPool[i];
                    
                    rect.Width = ctrl.Width + 4; // Um pouco maior
                    rect.Height = ctrl.Height + 4;
                    
                    Canvas.SetLeft(rect, ctrl.X - 2);
                    Canvas.SetTop(rect, ctrl.Y - 2);
                    
                    MainCanvas.Children.Add(rect);
                }
                
                // Sincroniza seleção da Lista (apenas o principal)
                if (_selectedControl != null)
                {
                    var found = _currentSkin.Controls.FirstOrDefault(c => c == _selectedControl);
                    if (found != null && TvControls.SelectedItem != found)
                    {
                        _isLoading = true; // Previne loop
                        // TreeView não tem SelectedItem setável diretamente de forma fácil sem ViewModel ou ContainerFromItem
                        // Mas podemos tentar achar o container se virtualização não atrapalhar
                        // Por enquanto, apenas expande e foca se possível, ou usa binding bidirecional se implementado (não está)
                        
                        // TODO: Implementar sincronização robusta de TreeView
                        // TvControls.Focus(); 
                        _isLoading = false;
                    }
                }
            }
        }

        private void LoadBackgroundImage()
        {
             if (!string.IsNullOrEmpty(_currentSkin.Background))
             {
                 var imgPath = ResolveImagePath(_currentSkin.Background);
                 if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                 {
                     try
                     {
                         ImgBackground.Source = new BitmapImage(new Uri(imgPath));
                         
                         // IMPORTANTE: Reseta o margin para centralizar corretamente
                         ImgBackground.Margin = new Thickness(0);
                         
                         TxtStatus.Text = $"✅ Background carregado: {_currentSkin.Background}";
                         return;
                     }
                     catch (Exception ex)
                     {
                         TxtStatus.Text = $"❌ Erro ao carregar background: {ex.Message}";
                     }
                 }
                 else
                 {
                     TxtStatus.Text = $"⚠️ Background não encontrado: {imgPath}";
                 }
             }
             
             // Se chegou aqui, limpa o background
             ImgBackground.Source = null;
             ImgBackground.Margin = new Thickness(0);
        }
        
        // --- Zoom & Pan Logic ---

        private Point _panOrigin;
        private bool _isPanning;

        private void MainCanvas_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Zoom only if Ctrl is pressed OR if it's the default behavior (configurable later)
            // For now: Always zoom if control not dragging
            
            // Se estiver arrastando algo, ignora zoom
            if (_isDragging) return;

            e.Handled = true;
            double zoomFactor = e.Delta > 0 ? 1.1 : 0.9;
            
            ApplyZoom(zoomFactor, e.GetPosition(InfiniteCanvas));
        }

        private void ApplyZoom(double zoomFactor, Point center)
        {
            double newScaleX = CanvasScale.ScaleX * zoomFactor;
            double newScaleY = CanvasScale.ScaleY * zoomFactor;

            // Limites de Zoom
            if (newScaleX < 0.1) newScaleX = 0.1;
            if (newScaleX > 5.0) newScaleX = 5.0;
            if (newScaleY < 0.1) newScaleY = 0.1;
            if (newScaleY > 5.0) newScaleY = 5.0;

            CanvasScale.ScaleX = newScaleX;
            CanvasScale.ScaleY = newScaleY;

            // Atualiza Slider sem disparar evento de loop
            _isInternalZoomUpdate = true;
            if (SldZoom != null) 
            {
                SldZoom.Value = newScaleX;
                if (TxtZoom != null) TxtZoom.Text = $"{(int)(newScaleX * 100)}%";
            }
            _isInternalZoomUpdate = false;
        }

        private bool _isInternalZoomUpdate = false;
        private void SldZoom_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInternalZoomUpdate) return;
            if (CanvasScale == null) return;
            
            CanvasScale.ScaleX = e.NewValue;
            CanvasScale.ScaleY = e.NewValue;
            if (TxtZoom != null) TxtZoom.Text = $"{(int)(e.NewValue * 100)}%";
        }

        private void BtnCenterView_Click(object sender, RoutedEventArgs e)
        {
            if (CanvasScale == null) return;
            CanvasScale.ScaleX = 1.0;
            CanvasScale.ScaleY = 1.0;
            if (CanvasTranslate != null) 
            {
                CanvasTranslate.X = 0;
                CanvasTranslate.Y = 0;
            }
            if (SldZoom != null) SldZoom.Value = 1.0;
        }

       // --- Interação (Mouse) ---
       
       private void MainCanvas_PreviewMouseDown(object sender, MouseButtonEventArgs e)
       {
           // Pan start: Middle Click OR Space + Left Click
           if (e.ChangedButton == MouseButton.Middle || (Keyboard.IsKeyDown(Key.Space) && e.ChangedButton == MouseButton.Left))
           {
               _isPanning = true;
               _panOrigin = e.GetPosition(this); // Pega posição relativa à janela
               MainCanvas.CaptureMouse();
               Cursor = Cursors.Hand;
               e.Handled = true;
           }
       }

       private void MainCanvas_PreviewMouseMove(object sender, MouseEventArgs e)
       {
           if (_isPanning)
           {
               if (e.LeftButton == MouseButtonState.Released && e.MiddleButton == MouseButtonState.Released)
               {
                   _isPanning = false;
                   MainCanvas.ReleaseMouseCapture();
                   Cursor = Cursors.Arrow;
                   return;
               }

                var currentPos = e.GetPosition(this);
               var deltaX = currentPos.X - _panOrigin.X;
               var deltaY = currentPos.Y - _panOrigin.Y;

               CanvasTranslate.X += deltaX;
               CanvasTranslate.Y += deltaY;

               _panOrigin = currentPos;
           }
       }
        
        // --- Interação (Mouse) ---

        private void MainCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var pos = e.GetPosition(MainCanvas);

            // Verifica se clicou em um controle (inclusive quando clica em elementos filhos como texto de erro)
            Border? border = null;
            if (e.OriginalSource is DependencyObject sourceObj)
            {
                if (IsResizeHandleSource(sourceObj))
                {
                    return;
                }
                border = FindVisualParent<Border>(sourceObj);
                if (border != null && border.Tag is not ControlData)
                {
                    border = null;
                }
            }

            // Fallback: se clicou em overlay/adorner, encontra controle pela posição
            if (border == null)
            {
                var topCtrl = FindTopControlAtPoint(pos);
                if (topCtrl != null)
                {
                    border = MainCanvas.Children.OfType<Border>().FirstOrDefault(b => b.Tag == topCtrl);
                }
            }

            if (border != null && border.Tag is ControlData ctrl)
            {
                BeginDragForControl(ctrl, border, pos, e);
            }
            else
            {
                // Clicou no canvas vazio - desfazer seleção
                _selectedControl = null;
                _selectedControls.Clear();
                _isBackgroundSelected = false;
                UpdateSelectionVisual();
                UpdatePropertiesPanel();
                TxtStatus.Text = "Seleção removida";
            }
        }

        private void BeginDragForControl(ControlData ctrl, Border border, Point pos, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _draggedElement = border;

            bool isCtrlPressed = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);

            if (isCtrlPressed)
            {
                if (_selectedControls.Contains(ctrl))
                {
                    _selectedControls.Remove(ctrl);
                    if (_selectedControl == ctrl) _selectedControl = _selectedControls.LastOrDefault();
                }
                else
                {
                    _selectedControls.Add(ctrl);
                    _selectedControl = ctrl;
                }
            }
            else
            {
                if (!_selectedControls.Contains(ctrl))
                {
                    _selectedControls.Clear();
                    _selectedControls.Add(ctrl);
                    _selectedControl = ctrl;
                }
                else
                {
                    _selectedControl = ctrl;
                }
            }

            _isBackgroundSelected = false;
            _clickPosition = pos;
            _originalPos = new Point(ctrl.X, ctrl.Y);

            _dragStartPositions.Clear();
            foreach (var c in _selectedControls)
            {
                _dragStartPositions.Add(c, new Point(c.X, c.Y));
            }

            UpdatePropertiesPanel();
            UpdateSelectionVisual();

            MainCanvas.CaptureMouse();
            e.Handled = true;

            TxtStatus.Text = _selectedControls.Count > 1 ? $"Movendo grupo ({_selectedControls.Count} itens)" : "Movendo: " + ctrl.Name;
        }

        private bool IsResizeHandleSource(DependencyObject sourceObj)
        {
            if (sourceObj is Shapes.Rectangle rect && rect.Tag is string tag &&
                (tag == "TopLeft" || tag == "TopRight" || tag == "BottomLeft" || tag == "BottomRight"))
            {
                return true;
            }

            var parentRect = FindVisualParent<Shapes.Rectangle>(sourceObj);
            return parentRect?.Tag is string ptag &&
                   (ptag == "TopLeft" || ptag == "TopRight" || ptag == "BottomLeft" || ptag == "BottomRight");
        }

        private static bool IsBackgroundLikeControl(ControlData c, int winWidth, int winHeight)
        {
            bool byName = c.Name.Contains("bg", StringComparison.OrdinalIgnoreCase) ||
                          c.Name.Contains("background", StringComparison.OrdinalIgnoreCase);
            bool byType = string.Equals(c.ControlType, "IMAGEPICTURE", StringComparison.OrdinalIgnoreCase);
            bool coversMostWindow = winWidth > 0 && winHeight > 0 &&
                                    c.Width >= (int)(winWidth * 0.8) &&
                                    c.Height >= (int)(winHeight * 0.8);
            return byName || (byType && coversMostWindow);
        }

        private ControlData? FindTopControlAtPoint(Point pos)
        {
            var hits = new List<(ControlData ctrl, int index, int area, bool isBackgroundLike)>();

            for (int i = 0; i < _currentSkin.Controls.Count; i++)
            {
                var c = _currentSkin.Controls[i];
                if (!c.IsVisible) continue;
                if (pos.X >= c.X && pos.X <= c.X + c.Width &&
                    pos.Y >= c.Y && pos.Y <= c.Y + c.Height)
                {
                    int area = Math.Max(1, c.Width * c.Height);
                    bool isBackgroundLike = IsBackgroundLikeControl(c, _currentSkin.Config.WindowWidth, _currentSkin.Config.WindowHeight);
                    hits.Add((c, i, area, isBackgroundLike));
                }
            }

            if (hits.Count == 0) return null;

            return hits
                .OrderBy(h => h.isBackgroundLike ? 1 : 0)
                .ThenBy(h => h.area)
                .ThenByDescending(h => h.index)
                .First()
                .ctrl;
        }

        private void MainCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && _draggedElement != null)
            {
                var pos = e.GetPosition(MainCanvas);
                double deltaX = pos.X - _clickPosition.X;
                double deltaY = pos.Y - _clickPosition.Y;
                
                // Aplica movimento a TODOS os controles selecionados
                foreach (var ctrl in _selectedControls)
                {
                    if (ctrl.IsLocked) continue;

                    if (_dragStartPositions.TryGetValue(ctrl, out Point startPos))
                    {
                        int newX = (int)(startPos.X + deltaX);
                        int newY = (int)(startPos.Y + deltaY);
                        
                        // Snap to grid (simples)
                        if (ChkSnapping.IsChecked == true)
                        {
                            newX = ((newX + GRID_SIZE / 2) / GRID_SIZE) * GRID_SIZE;
                            newY = ((newY + GRID_SIZE / 2) / GRID_SIZE) * GRID_SIZE;
                        }
                        
                        // Atualiza modelo
                        ctrl.X = newX;
                        ctrl.Y = newY;
                        
                        // Atualiza visual (Encontra o border correspondente)
                        // Otimização: Poderíamos ter um Dicionário<ControlData, Border> cacheado
                        foreach (var child in MainCanvas.Children)
                        {
                            if (child is Border b && b.Tag == ctrl)
                            {
                                Canvas.SetLeft(b, newX);
                                Canvas.SetTop(b, newY);
                                break;
                            }
                        }
                    }
                }

                UpdateSelectionVisual();
                UpdatePropertiesPanel(); // Atualiza valores X/Y em tempo real
            }
        }

        private void MainCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                _draggedElement = null;
                MainCanvas.ReleaseMouseCapture();
                
                // Registra comando de movimento para Undo/Redo
                // Se moveu mais de 0 pixels
                // bool moved = false; // This variable is not used in the new code.
                // if (_selectedControl != null) // Verifica se houve qualquer movimento baseando-se no principal
                // {
                //      // Verifica se a posição atual difere da original (usando o primeiro como referência é suficiente para saber se houve drag)
                //      // Mas para o comando precisamos ser precisos.
                // }

                // Cria comando apropriado
                if (_selectedControls.Count > 0)
                {
                     // Verifica se houve movimento real
                     if (_selectedControls.Any(c => c.X != (int)_dragStartPositions[c].X || c.Y != (int)_dragStartPositions[c].Y))
                     {
                         // Se tiver apenas 1, usa comando simples (para manter histórico mais limpo ou compatibilidade)
                         // Mas o MultiMoveCommand funciona para 1 também. Vamos uniformizar se possível.
                         // Por enquanto, manter compatibilidade com MoveControlCommand se for 1
                         
                         if (_selectedControls.Count == 1)
                         {
                             var ctrl = _selectedControls[0];
                             var start = _dragStartPositions[ctrl];
                             if (ctrl.X != (int)start.X || ctrl.Y != (int)start.Y)
                             {
                                 // Reverte para posição antiga para o comando executar "do zero" e gravar state
                                 // HACK: O Command padrão espera executar "do old para new". 
                                 // O nosso drag JÁ moveu.
                                 // O Command MoveControlCommand atualiza X/Y.
                                 // Então precisamos setar X/Y de volta para old, e deixar o command setar para new.
                                 int finalX = ctrl.X;
                                 int finalY = ctrl.Y;
                                 ctrl.X = (int)start.X;
                                 ctrl.Y = (int)start.Y;
                                 
                                 var cmd = new Commands.MoveControlCommand(ctrl, finalX, finalY);
                                 _cmdManager.ExecuteCommand(cmd);
                             }
                         }
                         else
                         {
                             // Multi Move
                             // Precisamos calcular o delta final
                             // Como todos moveram pelo mesmo delta (após snap), pegamos o delta do primeiro
                             var first = _selectedControls[0];
                             var start = _dragStartPositions[first];
                             int deltaX = first.X - (int)start.X;
                             int deltaY = first.Y - (int)start.Y;
                             
                             if (deltaX != 0 || deltaY != 0)
                             {
                                 // Reverte posições para o comando aplicar
                                 foreach(var c in _selectedControls)
                                 {
                                     var s = _dragStartPositions[c];
                                     c.X = (int)s.X;
                                     c.Y = (int)s.Y;
                                 }
                                 
                                 var cmd = new Commands.MultiMoveCommand(_selectedControls, deltaX, deltaY);
                                 _cmdManager.ExecuteCommand(cmd);
                             }
                         }
                         UpdateUndoRedoButtons();
                         TxtStatus.Text = _selectedControls.Count > 1 ? $"Grupo movido ({_selectedControls.Count} itens)" : "Movimento concluído";
                     }
                }
                // Sincroniza UI final
                RefreshUI();
            }
        }

        // --- Painel de Propriedades ---

        private void UpdatePropertiesPanel()
    {
        _isLoading = true;
        
        string previewImage = "";
        
        if (_isBackgroundSelected)
        {
            // Mostra propriedades do background
            PropName.Text = "🖼️ BACKGROUND";
            PropX.Text = ImgBackground.Margin.Left.ToString("F0");
            PropY.Text = ImgBackground.Margin.Top.ToString("F0");
            PropWidth.Text = ImgBackground.ActualWidth > 0 ? ImgBackground.ActualWidth.ToString("F0") : "Auto";
            PropHeight.Text = ImgBackground.ActualHeight > 0 ? ImgBackground.ActualHeight.ToString("F0") : "Auto";
            PropImgNormal.Text = _currentSkin.Background;
            PropImgHover.Text = "";
            PropImgPressed.Text = "";
            PropText.Text = "";
            
            // Preview do background
            previewImage = _currentSkin.Background;
            
            // Desabilita campos que não se aplicam ao background
            PropName.IsReadOnly = true;
            PropWidth.IsReadOnly = true;
            PropHeight.IsReadOnly = true;
            PropText.IsReadOnly = true;
        }
        else if (_selectedControl != null)
        {
            PropName.Text = _selectedControl.Name;
            PropX.Text = _selectedControl.X.ToString();
            PropY.Text = _selectedControl.Y.ToString();
            PropWidth.Text = _selectedControl.Width.ToString();
            PropHeight.Text = _selectedControl.Height.ToString();
            PropImgNormal.Text = _selectedControl.ImageNormal;
            PropImgHover.Text = _selectedControl.ImageHover;
            PropImgPressed.Text = _selectedControl.ImagePressed;
            PropText.Text = _selectedControl.Text;
            
            // Preview da imagem normal
            previewImage = _selectedControl.ImageNormal;
            
            // Reabilita todos os campos (considerando IsLocked e DesignerSafe)
            bool isLocked = _selectedControl.IsLocked;
            bool isSafe = ChkDesignerSafe.IsChecked == true;
            bool readOnly = isLocked || isSafe;

            PropName.IsReadOnly = isLocked; // Nome pode ser editado em modo safe? Talvez sim, mas travado trava tudo
            PropX.IsReadOnly = readOnly;
            PropY.IsReadOnly = readOnly;
            PropWidth.IsReadOnly = readOnly;
            PropHeight.IsReadOnly = readOnly;
            // Texto continua editavel em modo seguro; apenas bloqueia quando o controle estiver travado.
            PropText.IsReadOnly = isLocked;
            
            // Visual feedback for locked/safe state usando brushes do tema
            var normalBorder = ThemeBrush("BorderColor", Brushes.Gray);
            var readOnlyBorder = ThemeBrush("TextSecondary", Brushes.Gray);
            var invalidBorder = ThemeBrush("DangerColor", Brushes.Red);
            var brush = readOnly ? readOnlyBorder : normalBorder;
            PropName.BorderBrush = isLocked ? invalidBorder : normalBorder;
            PropX.BorderBrush = brush;
            PropY.BorderBrush = brush;
            PropWidth.BorderBrush = brush;
            PropHeight.BorderBrush = brush;
        }
        else
        {
            PropName.Text = "";
            PropX.Text = "";
            PropY.Text = "";
            PropWidth.Text = "";
            PropHeight.Text = "";
            PropImgNormal.Text = ""; 
            PropImgHover.Text = "";
            PropImgPressed.Text = "";
            PropText.Text = "";
            
            PropName.IsReadOnly = false;
            PropWidth.IsReadOnly = false;
            PropHeight.IsReadOnly = false;
            PropText.IsReadOnly = true;
        }
        
        UpdateImagePreview(previewImage);
        
        _isLoading = false;
    }

    private void UpdateImagePreview(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath))
        {
            PnlImagePreview.Visibility = Visibility.Collapsed;
            return;
        }

        try
        {
            string? fullPath = ResolveImagePath(imagePath);
            
            if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
            {
                var image = ImageLoaderService.Load(fullPath);
                if (image != null)
                {
                    ImgPropertyPreview.Source = image;
                    TxtPreviewInfo.Text = $"{image.Width} x {image.Height} ({Path.GetExtension(fullPath).ToUpper().Replace(".","")})";
                    PnlImagePreview.Visibility = Visibility.Visible;
                }
                else
                {
                    PnlImagePreview.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                PnlImagePreview.Visibility = Visibility.Collapsed;
            }
        }
        catch
        {
            PnlImagePreview.Visibility = Visibility.Collapsed;
        }
    }
        
        private void TvControls_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (_isLoading) return;
            // O sender pode ser o TreeView ou um TreeViewItem, mas e.NewValue é o dado
            if (e.NewValue is ControlData ctrl)
            {
                _selectedControl = ctrl;
                _selectedControls.Clear();
                _selectedControls.Add(ctrl);
                _isBackgroundSelected = false;
                UpdateSelectionVisual();
                UpdatePropertiesPanel();
            }
        }

        // --- Sistema de Commit Tardio para Propriedades ---
        
        private void PropName_LostFocus(object sender, RoutedEventArgs e) => ApplyNameChange();
        private void PropX_LostFocus(object sender, RoutedEventArgs e) => ApplyXChange();
        private void PropY_LostFocus(object sender, RoutedEventArgs e) => ApplyYChange();
        private void PropWidth_LostFocus(object sender, RoutedEventArgs e) => ApplyWidthChange();
        private void PropHeight_LostFocus(object sender, RoutedEventArgs e)
        {
             ApplyHeightChange();
        }

        // --- Eventos de Scroll/Setas para inputs numéricos ---

        private void NumericProps_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (sender is TextBox txt && int.TryParse(txt.Text, out int val))
            {
                int change = e.Delta > 0 ? 1 : -1;
                
                // Acelera com Shift/Ctrl
                if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)) change *= 10;
                
                // Aplica mudança
                val += change;
                txt.Text = val.ToString();
                
                // Dispara o update
                if (txt == PropX) ApplyXChange();
                else if (txt == PropY) ApplyYChange();
                else if (txt == PropWidth) ApplyWidthChange();
                else if (txt == PropHeight) ApplyHeightChange();
                
                e.Handled = true;
            }
        }

        private void NumericProps_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is TextBox txt && (e.Key == Key.Up || e.Key == Key.Down))
            {
                if (int.TryParse(txt.Text, out int val))
                {
                    int change = e.Key == Key.Up ? 1 : -1;
                    
                    // Acelera com Shift
                    if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)) change *= 10;
                    
                    val += change;
                    txt.Text = val.ToString();
                    
                    // Dispara o update
                    if (txt == PropX) ApplyXChange();
                    else if (txt == PropY) ApplyYChange();
                    else if (txt == PropWidth) ApplyWidthChange();
                    else if (txt == PropHeight) ApplyHeightChange();
                }
                e.Handled = true;
            }
        }
        
        private void PropImgNormal_LostFocus(object sender, RoutedEventArgs e) => ApplyImgNormalChange();
        private void PropImgHover_LostFocus(object sender, RoutedEventArgs e) => ApplyImgHoverChange();
        private void PropImgPressed_LostFocus(object sender, RoutedEventArgs e) => ApplyImgPressedChange();
        private void PropText_LostFocus(object sender, RoutedEventArgs e) => ApplyTextChange();

        private void BtnApplyName_Click(object sender, RoutedEventArgs e) => ApplyNameChange();

        private void BtnApplyX_Click(object sender, RoutedEventArgs e) => ApplyXChange();
        private void BtnApplyY_Click(object sender, RoutedEventArgs e) => ApplyYChange();
        private void BtnApplyWidth_Click(object sender, RoutedEventArgs e) => ApplyWidthChange();
        private void BtnApplyHeight_Click(object sender, RoutedEventArgs e) => ApplyHeightChange();
        private void BtnApplyText_Click(object sender, RoutedEventArgs e) => ApplyTextChange();
        private void BtnApplyImgNormal_Click(object sender, RoutedEventArgs e) => ApplyImgNormalChange();
        private void BtnApplyImgHover_Click(object sender, RoutedEventArgs e) => ApplyImgHoverChange();
        private void BtnApplyImgPressed_Click(object sender, RoutedEventArgs e) => ApplyImgPressedChange();

        private void ApplyNameChange()
        {
            if (_selectedControl == null || _isLoading) return;
            
            if (ValidationService.IsValidName(PropName.Text, _currentSkin.Controls, _selectedControl, out string error))
            {
                SetFieldValidationState(PropName, true, null);
                string oldValue = _selectedControl.Name;
                string newValue = PropName.Text;
                
                if (oldValue != newValue)
                {
                    var cmd = new ChangePropertyCommand(_selectedControl, "Name", oldValue, newValue);
                    _cmdManager.ExecuteCommand(cmd);
                    UpdateUndoRedoButtons();
                    RefreshUI();
                    TxtStatus.Text = $"Nome alterado: {oldValue} → {newValue}";
                }
            }
            else
            {
                SetFieldValidationState(PropName, false, error);
            }
        }

        // REAL-TIME VALIDATION

        private void SetFieldValidationState(System.Windows.Controls.Control field, bool isValid, string message)
        {
            if (isValid)
            {
                field.BorderBrush = ThemeBrush("BorderColor", Brushes.Gray);
                field.ToolTip = null; // Restore default tooltip? Or clear error tooltip
            }
            else
            {
                field.BorderBrush = ThemeBrush("DangerColor", Brushes.Red);
                field.ToolTip = message;
            }
        }

        private void PropName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedControl == null || _isLoading) return;
            
            bool isValid = ValidationService.IsValidName(PropName.Text, _currentSkin.Controls, _selectedControl, out string error);
            SetFieldValidationState(PropName, isValid, error);
            
            // Enable/Disable apply button?
            // For now just visual feedback. 
        }

        private void NumericProp_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedControl == null || _isLoading) return;
            if (sender is not TextBox txt) return;

            // Determine if it needs to be positive (Width/Height)
            bool mustBePositive = txt == PropWidth || txt == PropHeight;
            
            bool isValid = ValidationService.IsValidInteger(txt.Text, out int val, mustBePositive);
            string error = isValid ? "" : (mustBePositive ? "Deve ser inteiro positivo" : "Deve ser inteiro");
            
            SetFieldValidationState(txt, isValid, error);
        }

        private void ApplyXChange()
        {
            if (_isLoading) return;
            
            if (_isBackgroundSelected)
            {
                if (double.TryParse(PropX.Text, out double newValue))
                {
                    double oldValue = ImgBackground.Margin.Left;
                    if (Math.Abs(oldValue - newValue) > 0.1)
                    {
                        ImgBackground.Margin = new Thickness(newValue, ImgBackground.Margin.Top, 
                                                           ImgBackground.Margin.Right, ImgBackground.Margin.Bottom);
                        TxtStatus.Text = $"🖼️ Background X: {oldValue:F0} → {newValue:F0}";
                    }
                }
                else
                {
                    // Validation failed
                    SetFieldValidationState(PropX, false, "Inválido");
                }
            }
            else if (_selectedControl != null)
            {
                if (ValidationService.IsValidInteger(PropX.Text, out int newValue))
                {
                    SetFieldValidationState(PropX, true, null);
                    int oldValue = _selectedControl.X;
                    if (oldValue != newValue)
                    {
                        var cmd = new ChangePropertyCommand(_selectedControl, "X", oldValue, newValue);
                        _cmdManager.ExecuteCommand(cmd);
                        UpdateUndoRedoButtons();
                        RefreshUI();
                        // TxtStatus.Text = $"X alterado: {oldValue} → {newValue}"; // Optional spam
                    }
                }
                else
                {
                     SetFieldValidationState(PropX, false, "Valor inválido");
                     // Do NOT reset text here, let user correct it
                }
            }
        }

        private void ApplyYChange()
        {
            if (_isLoading) return;
            
            if (_isBackgroundSelected)
            {
                if (double.TryParse(PropY.Text, out double newValue))
                {
                    double oldValue = ImgBackground.Margin.Top;
                    if (Math.Abs(oldValue - newValue) > 0.1)
                    {
                        ImgBackground.Margin = new Thickness(ImgBackground.Margin.Left, newValue, 
                                                           ImgBackground.Margin.Right, ImgBackground.Margin.Bottom);
                        TxtStatus.Text = $"🖼️ Background Y: {oldValue:F0} → {newValue:F0}";
                        SetFieldValidationState(PropY, true, null);
                    }
                }
                else
                {
                     SetFieldValidationState(PropY, false, "Valor inválido");
                }
            }
            else if (_selectedControl != null)
            {
                if (ValidationService.IsValidInteger(PropY.Text, out int newValue))
                {
                    SetFieldValidationState(PropY, true, null);
                    int oldValue = _selectedControl.Y;
                    if (oldValue != newValue)
                    {
                        var cmd = new ChangePropertyCommand(_selectedControl, "Y", oldValue, newValue);
                        _cmdManager.ExecuteCommand(cmd);
                        UpdateUndoRedoButtons();
                        RefreshUI();
                        TxtStatus.Text = $"Y alterado: {oldValue} → {newValue}";
                    }
                }
                else
                {
                    SetFieldValidationState(PropY, false, "Valor inválido");
                }
            }
        }

        private void ApplyWidthChange()
        {
            if (_selectedControl == null || _isLoading) return;
            
            if (ValidationService.IsValidInteger(PropWidth.Text, out int newValue, true))
            {
                SetFieldValidationState(PropWidth, true, null);
                int oldValue = _selectedControl.Width;
                if (oldValue != newValue)
                {
                    var cmd = new ChangePropertyCommand(_selectedControl, "Width", oldValue, newValue);
                    _cmdManager.ExecuteCommand(cmd);
                    UpdateUndoRedoButtons();
                    RefreshUI();
                    TxtStatus.Text = $"Largura alterada: {oldValue} → {newValue}";
                }
            }
            else
            {
                SetFieldValidationState(PropWidth, false, "Deve ser positivo");
            }
        }

        private void ApplyHeightChange()
        {
            if (_selectedControl == null || _isLoading) return;
            
            if (ValidationService.IsValidInteger(PropHeight.Text, out int newValue, true))
            {
                SetFieldValidationState(PropHeight, true, null);
                int oldValue = _selectedControl.Height;
                if (oldValue != newValue)
                {
                    var cmd = new ChangePropertyCommand(_selectedControl, "Height", oldValue, newValue);
                    _cmdManager.ExecuteCommand(cmd);
                    UpdateUndoRedoButtons();
                    RefreshUI();
                    TxtStatus.Text = $"Altura alterada: {oldValue} → {newValue}";
                }
            }
            else
            {
                SetFieldValidationState(PropHeight, false, "Deve ser positivo");
            }
        }

        private void ApplyTextChange()
        {
            if (_selectedControl == null || _isLoading) return;

            string oldValue = _selectedControl.Text ?? "";
            string newValue = PropText.Text ?? "";

            if (oldValue != newValue)
            {
                var cmd = new ChangePropertyCommand(_selectedControl, "Text", oldValue, newValue);
                _cmdManager.ExecuteCommand(cmd);
                if (_currentMode == EditorMode.Interface)
                {
                    UpdateSelectedControlTextInXml(_selectedControl, newValue);
                }
                UpdateUndoRedoButtons();
                RefreshUI();
                TxtStatus.Text = "Texto do controle atualizado";
            }
        }

        private void UpdateSelectedControlTextInXml(ControlData control, string newText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtXmlEditor.Text))
                {
                    return;
                }

                int start = TxtXmlEditor.Text.IndexOf('<');
                if (start < 0) return;

                var xmlText = TxtXmlEditor.Text.Substring(start);
                var xdoc = XDocument.Parse(xmlText);
                var root = xdoc.Root;
                if (root == null) return;

                var node = root.Descendants()
                    .FirstOrDefault(x => string.Equals(GetXmlAttr(x, "Name", "name"), control.Name, StringComparison.OrdinalIgnoreCase));
                if (node == null) return;

                var textNode = node.Elements()
                    .FirstOrDefault(x => x.Name.LocalName.Equals("Text", StringComparison.OrdinalIgnoreCase));

                if (textNode == null)
                {
                    textNode = new XElement("Text");
                    node.AddFirst(textNode);
                }

                textNode.SetAttributeValue("String", newText ?? "");

                _isUpdatingXmlFromCode = true;
                TxtXmlEditor.Text = xdoc.ToString();
                _isUpdatingXmlFromCode = false;
            }
            catch
            {
                _isUpdatingXmlFromCode = false;
            }
        }

        private void ApplyImgNormalChange()
        {
            if (_isLoading) return;
            
            if (_isBackgroundSelected)
            {
                string oldValue = _currentSkin.Background ?? "";
                string newValue = PropImgNormal.Text;
                
                if (oldValue != newValue)
                {
                    _currentSkin.Background = newValue;
                    ClearImageResolutionCache();
                    LoadBackgroundImage();
                    TxtStatus.Text = $"🖼️ Background alterado";
                }
            }
            else if (_selectedControl != null)
            {
                string oldValue = _selectedControl.ImageNormal ?? "";
                string newValue = PropImgNormal.Text;
                
                if (oldValue != newValue)
                {
                    var cmd = new ChangePropertyCommand(_selectedControl, "ImageNormal", oldValue, newValue);
                    _cmdManager.ExecuteCommand(cmd);
                    UpdateUndoRedoButtons();
                    ClearImageResolutionCache();
                    RefreshUI();
                    TxtStatus.Text = $"Imagem Normal alterada";
                }
            }
        }

        private void ApplyImgHoverChange()
        {
            if (_selectedControl == null || _isLoading) return;
            
            string oldValue = _selectedControl.ImageHover ?? "";
            string newValue = PropImgHover.Text;
            
            if (oldValue != newValue)
            {
                var cmd = new ChangePropertyCommand(_selectedControl, "ImageHover", oldValue, newValue);
                _cmdManager.ExecuteCommand(cmd);
                UpdateUndoRedoButtons();
                ClearImageResolutionCache();
                RefreshUI();
                TxtStatus.Text = $"Imagem Hover alterada";
            }
        }

        private void ApplyImgPressedChange()
        {
            if (_selectedControl == null || _isLoading) return;
            
            string oldValue = _selectedControl.ImagePressed ?? "";
            string newValue = PropImgPressed.Text;
            
            if (oldValue != newValue)
            {
                var cmd = new ChangePropertyCommand(_selectedControl, "ImagePressed", oldValue, newValue);
                _cmdManager.ExecuteCommand(cmd);
                UpdateUndoRedoButtons();
                ClearImageResolutionCache();
                RefreshUI();
                TxtStatus.Text = $"Imagem Pressed alterada";
            }
        }

        private void PropBackground_LostFocus(object sender, RoutedEventArgs e) => ApplyBackgroundChange();
        
        private void BtnApplyBackground_Click(object sender, RoutedEventArgs e) => ApplyBackgroundChange();

        private void ApplyBackgroundChange()
        {
            if (_isLoading) return;
            
            string oldValue = _currentSkin.Background ?? "";
            string newValue = PropBackground.Text;
            
            if (oldValue != newValue)
            {
                _currentSkin.Background = newValue;
                ClearImageResolutionCache();
                LoadBackgroundImage();
                TxtStatus.Text = $"🖼️ Fundo Global alterado: {newValue}";
            }
        }

        private void Config_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isLoading || _currentSkin == null) return;
             if (int.TryParse(PropWinWidth.Text, out int w)) _currentSkin.Config.WindowWidth = w;
             if (int.TryParse(PropWinHeight.Text, out int h)) _currentSkin.Config.WindowHeight = h;
             _currentSkin.Background = PropBackground.Text;

             PatcherFrame.Width = Math.Max(100, _currentSkin.Config.WindowWidth);
             PatcherFrame.Height = Math.Max(100, _currentSkin.Config.WindowHeight);
        }

        private void ChkShowGrid_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (GridOverlay != null)
                GridOverlay.Visibility = (ChkShowGrid.IsChecked == true) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ChkDesignerSafe_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized || PropX == null) return;

            // Ativa/Desativa edição direta de coordenadas
            bool isSafe = ChkDesignerSafe.IsChecked == true;
            
            PropX.IsReadOnly = isSafe;
            PropY.IsReadOnly = isSafe;
            PropWidth.IsReadOnly = isSafe;
            PropHeight.IsReadOnly = isSafe;
            if (PropText != null) PropText.IsReadOnly = _selectedControl?.IsLocked == true;
            
            // Visualmente indica que está travado
            var brush = isSafe
                ? ThemeBrush("TextSecondary", Brushes.Gray)
                : ThemeBrush("BorderColor", Brushes.Gray);
            PropX.BorderBrush = brush;
            PropY.BorderBrush = brush;
            PropWidth.BorderBrush = brush;
            PropHeight.BorderBrush = brush;
            
            // Força Snapping no modo seguro
            if (isSafe && ChkSnapping != null) ChkSnapping.IsChecked = true;
        }

        private void UpdateUndoRedoButtons()
        {
            // Poderíamos habilitar/desabilitar botões na UI com base nisso
            // BtnUndo.IsEnabled = _cmdManager.CanUndo;
            // BtnRedo.IsEnabled = _cmdManager.CanRedo;
        }

        // --- Ações / Botões ---

        private void BtnAddControl_Click(object sender, RoutedEventArgs e)
        {
            string selectedTemplate = CmbTemplates.SelectedItem as string ?? "Generic";
            Enum.TryParse(selectedTemplate, out Services.ControlType type);
            var newCtrl = Services.ControlTemplateService.CreateTemplate(type, 50, 50);
            
            var cmd = new AddControlCommand(_currentSkin.Controls, newCtrl);
            _cmdManager.ExecuteCommand(cmd);
            UpdateUndoRedoButtons();
            
            RefreshUI();
            
            _selectedControl = newCtrl;
            _isBackgroundSelected = false;
            UpdateSelectionVisual();
            UpdatePropertiesPanel();
            TxtStatus.Text = "✅ Novo controle adicionado";
        }

        private void BtnDeleteControl_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedControls.Count > 0)
            {
                var result = MessageBox.Show($"Tem certeza que deseja remover {_selectedControls.Count} item(s)?", "Confirmar Exclusão", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var cmd = new Commands.MultiDeleteCommand(_currentSkin.Controls, _selectedControls);
                    _cmdManager.ExecuteCommand(cmd);
                    UpdateUndoRedoButtons();
                    
                    _selectedControl = null;
                    _selectedControls.Clear();
                    _isBackgroundSelected = false;
                    RefreshUI();
                    TxtStatus.Text = "✅ Controles removidos";
                }
            }
            else if (_selectedControl != null) // Fallback (não deve ser necessário se _selectedControl estiver sincronizado)
            {
                 var cmd = new DeleteControlCommand(_currentSkin.Controls, _selectedControl);
                 _cmdManager.ExecuteCommand(cmd);
                 UpdateUndoRedoButtons();
                 
                 _selectedControl = null;
                 _selectedControls.Clear();
                 RefreshUI();
                 TxtStatus.Text = "✅ Controle removido";
            }
            else
            {
                MessageBox.Show("⚠️ Selecione controles para remover", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSaveXml_Click(object sender, RoutedEventArgs e)
        {
            // Simplesmente chama o salvar global que já tem o desvio para XML se estiver na aba certa
            BtnSave_Click(sender, e);
        }

        private static string EnsureUnicodeXmlDeclaration(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
            {
                return "";
            }

            var trimmed = xml.TrimStart();
            if (trimmed.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase))
            {
                // Remove the entire XML declaration line
                int endOfDecl = xml.IndexOf("?>", StringComparison.OrdinalIgnoreCase);
                if (endOfDecl >= 0)
                {
                    return xml.Substring(endOfDecl + 2).TrimStart();
                }
            }

            return xml;
        }

        private void TxtXmlSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = TxtXmlSearch.Text;
            if (string.IsNullOrEmpty(searchText)) return;

            var xmlText = TxtXmlEditor.Text;
            int index = xmlText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase);

            if (index >= 0)
            {
                TxtXmlEditor.Focus();
                TxtXmlEditor.Select(index, searchText.Length);
                TxtXmlEditor.ScrollToLine(TxtXmlEditor.GetLineIndexFromCharacterIndex(index));
            }
        }

        private void BtnClearXmlSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtXmlSearch.Text = "";
            TxtXmlSearch.Focus();
        }

        private void BtnSaveProject_Click(object sender, RoutedEventArgs e)
        {
            string defaultName = _currentMode == EditorMode.Patcher
                ? Path.GetFileNameWithoutExtension(_skinPath)
                : (Path.GetFileName(_interfacesFolder) ?? "Projeto Interface");

            string? projectName = PromptForProjectName(defaultName);
            if (string.IsNullOrWhiteSpace(projectName))
            {
                TxtStatus.Text = "⚠️ Salvar projeto cancelado";
                return;
            }

            SaveCurrentProjectSnapshot(projectName);
            TxtStatus.Text = $"✅ Projeto '{projectName}' salvo nos recentes ({DateTime.Now:HH:mm:ss})";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // VALIDAÇÃO COMPLETA OBRIGATÓRIA
            var errors = Services.ValidationService.ValidateSkin(_currentSkin, _imageRootPath);
            
            if (errors.Count > 0)
            {
                var errorMessage = "⚠️ EXISTEM AVISOS NO LAYOUT:\n\n" + string.Join("\n", errors.Take(15));
                
                if (errors.Count > 15)
                    errorMessage += $"\n\n... e mais {errors.Count - 15} aviso(s)";
                    
                errorMessage += "\n\nDeseja salvar mesmo com esses problemas?";
                
                var result = MessageBox.Show(errorMessage, "Avisos de Validação", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.No)
                {
                    TxtStatus.Text = $"❌ Salvar cancelado pelo usuário.";
                    return;
                }
            }

            // Cria backup antes de salvar
            try
            {
                if (File.Exists(_skinPath))
                {
                    var backupPath = _skinPath + ".bak";
                    File.Copy(_skinPath, backupPath, true);
                }
            }
            catch
            {
                // Ignora erro de backup
            }

            // Salva o arquivo
            try
            {
                // Prioridade: Se estiver no Modo Interface (Tab selecionada), salva o TEXTO do editor
                if (TabInterfaces != null && TabInterfaces.IsSelected && !string.IsNullOrEmpty(_config.CurrentInterfaceFile))
                {
                    var fullPath = Path.Combine(_interfacesFolder, _config.CurrentInterfaceFile);
                    var unicodeXml = EnsureUnicodeXmlDeclaration(TxtXmlEditor.Text);
                    File.WriteAllText(fullPath, unicodeXml, Encoding.Unicode);
                    SaveCurrentProjectSnapshot();
                    TxtStatus.Text = $"✅ XML da Interface salvo em " + DateTime.Now.ToShortTimeString();
                    MessageBox.Show("✅ Código XML salvo com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (_currentFormat != null)
                {
                    // Usa o adaptador para salvar
                    var doc = new Models.EditorDocument
                    {
                        Width = _currentSkin.Config.WindowWidth,
                        Height = _currentSkin.Config.WindowHeight,
                        Background = _currentSkin.Background,
                        Controls = _currentSkin.Controls,
                        OriginalModel = _currentSkin, // Passa o modelo original para preservar dados extras
                        SourceFormat = _currentFormat
                    };
                    
                    _currentFormat.Save(doc, _skinPath);
                    SaveCurrentProjectSnapshot();
                    TxtStatus.Text = $"✅ Salvo ({_currentFormat.Name}) em " + DateTime.Now.ToShortTimeString();
                }
                else
                {
                    // Fallback para salvamento direto (Legacy)
                    var serializer = new XmlSerializer(typeof(SkinConfig));
                    using (var stream = new FileStream(_skinPath, FileMode.Create))
                    {
                        serializer.Serialize(stream, _currentSkin);
                    }
                    SaveCurrentProjectSnapshot();
                    TxtStatus.Text = "✅ Salvo (Legacy) em " + DateTime.Now.ToShortTimeString();
                }
                
                MessageBox.Show("✅ Arquivo salvo com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Erro ao salvar: " + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnUndo_Click(object sender, RoutedEventArgs e)
        {
            if (_cmdManager.CanUndo)
            {
                _cmdManager.Undo();
                UpdateUndoRedoButtons();
                RefreshUI();
                TxtStatus.Text = "Desfeito";
            }
        }

        private void BtnRedo_Click(object sender, RoutedEventArgs e)
        {
             if (_cmdManager.CanRedo)
            {
                _cmdManager.Redo();
                UpdateUndoRedoButtons();
                RefreshUI();
                TxtStatus.Text = "Refeito";
            }
        }
        
        private void BtnReload_Click(object sender, RoutedEventArgs e)
        {
            LoadSkin();
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            var helpWin = new Windows.HelpWindow();
            helpWin.Owner = this;
            helpWin.ShowDialog();
        }

        private void BtnToggleXmlPanel_Click(object sender, RoutedEventArgs e)
        {
            _isXmlPanelVisible = !_isXmlPanelVisible;
            if (_isXmlPanelVisible)
            {
                XmlPanel.Visibility = Visibility.Visible;
                XmlColumnSplitter.Visibility = Visibility.Visible;
                XmlColumn.Width = _lastXmlColumnWidth.Value > 0 ? _lastXmlColumnWidth : new GridLength(420);
                BtnToggleXmlPanel.Content = T("btn_hide_xml");
            }
            else
            {
                if (XmlColumn.Width.Value > 0)
                {
                    _lastXmlColumnWidth = XmlColumn.Width;
                }
                XmlPanel.Visibility = Visibility.Collapsed;
                XmlColumnSplitter.Visibility = Visibility.Collapsed;
                XmlColumn.Width = new GridLength(0);
                BtnToggleXmlPanel.Content = T("btn_show_xml");
            }
        }

        private void BtnTogglePropertiesPanel_Click(object sender, RoutedEventArgs e)
        {
            _isPropertiesPanelVisible = !_isPropertiesPanelVisible;
            if (_isPropertiesPanelVisible)
            {
                PropertiesPanel.Visibility = Visibility.Visible;
                PropertiesRowSplitter.Visibility = Visibility.Visible;
                BottomPropsRow.Height = _lastPropertiesRowHeight.Value > 0 ? _lastPropertiesRowHeight : new GridLength(260);
                BtnTogglePropsPanel.Content = T("btn_hide_props");
            }
            else
            {
                if (BottomPropsRow.Height.Value > 0)
                {
                    _lastPropertiesRowHeight = BottomPropsRow.Height;
                }
                PropertiesPanel.Visibility = Visibility.Collapsed;
                PropertiesRowSplitter.Visibility = Visibility.Collapsed;
                BottomPropsRow.Height = new GridLength(0);
                BtnTogglePropsPanel.Content = T("btn_show_props");
            }
        }

        private string? PromptForProjectName(string defaultName)
        {
            var dialog = new Window
            {
                Title = T("dialog_project_title"),
                Width = 420,
                Height = 170,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 30))
            };

            var root = new Grid { Margin = new Thickness(14) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var lbl = new TextBlock
            {
                Text = T("dialog_project_name"),
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var txt = new TextBox
            {
                Text = defaultName ?? "",
                Margin = new Thickness(0, 0, 0, 12),
                Padding = new Thickness(8, 4, 8, 4)
            };

            var buttons = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Right
            };

            var btnCancel = new Button { Content = T("dialog_cancel"), Width = 80, Margin = new Thickness(0, 0, 8, 0) };
            var btnSave = new Button { Content = T("dialog_save"), Width = 80 };

            string? result = null;

            btnCancel.Click += (_, _) =>
            {
                dialog.DialogResult = false;
                dialog.Close();
            };

            btnSave.Click += (_, _) =>
            {
                result = txt.Text?.Trim();
                dialog.DialogResult = true;
                dialog.Close();
            };

            txt.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    result = txt.Text?.Trim();
                    dialog.DialogResult = true;
                    dialog.Close();
                }
            };

            buttons.Children.Add(btnCancel);
            buttons.Children.Add(btnSave);

            Grid.SetRow(lbl, 0);
            Grid.SetRow(txt, 1);
            Grid.SetRow(buttons, 2);
            root.Children.Add(lbl);
            root.Children.Add(txt);
            root.Children.Add(buttons);
            dialog.Content = root;

            var ok = dialog.ShowDialog();
            return ok == true ? result : null;
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var tag = btn?.Tag?.ToString(); // Normal, Hover, etc.
            
            var dlg = new OpenFileDialog { InitialDirectory = _imageRootPath, Filter = "Imagens|*.png;*.jpg;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                var relPath = GetRelativeImagePath(dlg.FileName);
                
                if (tag == "Normal") PropImgNormal.Text = relPath;
                else if (tag == "Hover") PropImgHover.Text = relPath;
                else if (tag == "Pressed") PropImgPressed.Text = relPath;
            }
        }
        
        private void BtnSelectBackground_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { InitialDirectory = _imageRootPath, Filter = "Imagens|*.png;*.jpg;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                var relPath = GetRelativeImagePath(dlg.FileName);
                PropBackground.Text = relPath;
                
                // Aplica imediatamente a mudança
                _currentSkin.Background = relPath;
                ClearImageResolutionCache();
                LoadBackgroundImage();
                
                TxtStatus.Text = "🖼️ Fundo Global alterado: " + relPath;
            }
        }
        
        // --- Drag & Drop & Zoom ---

        private void MainCanvas_Drop(object sender, DragEventArgs e)
        {
            try
            {
                // 1. Tenta identificar se o drop veio da biblioteca (PatcherEditor.Models.ControlTemplate ou string de tipo)
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string data = e.Data.GetData(DataFormats.StringFormat) as string ?? "";
                    
                    // Verifica se é um arquivo (começa com letra de drive ou \ ou /)
                    bool isPath = data.Contains(":\\") || data.StartsWith("\\") || data.StartsWith("/") || Path.IsPathRooted(data);

                    if (!isPath && Enum.TryParse(typeof(Services.ControlType), data, out object? typeObj))
                    {
                        var type = (Services.ControlType)typeObj;
                        var pos = e.GetPosition(MainCanvas);
                        CreateControlFromTemplate(type, pos);
                        return;
                    }
                    
                    // Se não for template, assume caminho de arquivo
                    HandleFileDrop(data, e.GetPosition(MainCanvas));
                }
                else if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    // 3. Arquivos dropados do Windows Explorer
                    var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                    var file = files?.FirstOrDefault();
                    if (!string.IsNullOrEmpty(file))
                    {
                        HandleFileDrop(file, e.GetPosition(MainCanvas));
                    }
                }
            }
            catch (Exception ex)
            {
                TxtStatus.Text = $"❌ Erro ao criar controle: {ex.Message}";
            }
        }

        private void CreateControlFromTemplate(Services.ControlType type, Point pos)
        {
            // Cria o controle usando a factory
            var newCtrl = Services.ControlTemplateService.CreateTemplate(type, (int)pos.X, (int)pos.Y);
            
            // Aplica snapping
            if (ChkSnapping.IsChecked == true)
            {
                newCtrl.X = (int)(Math.Round(newCtrl.X / (double)GRID_SIZE) * GRID_SIZE);
                newCtrl.Y = (int)(Math.Round(newCtrl.Y / (double)GRID_SIZE) * GRID_SIZE);
            }

            // Adiciona via command para suportar Undo
            var cmd = new AddControlCommand(_currentSkin.Controls, newCtrl);
            _cmdManager.ExecuteCommand(cmd);
            UpdateUndoRedoButtons();
            
            RefreshUI();
            
            _selectedControl = newCtrl;
            _isBackgroundSelected = false;
            UpdateSelectionVisual();
            UpdatePropertiesPanel();
            
            TxtStatus.Text = $"✅ Novo {type} criado em ({newCtrl.X}, {newCtrl.Y})";
        }

        private void HandleFileDrop(string filePath, Point dropPos)
        {
             if (string.IsNullOrEmpty(filePath)) return;

            // Resolve caminho relativo/absoluto antes de qualquer operacao
            string resolvedDropPath = filePath;
            if (!Path.IsPathRooted(resolvedDropPath) || !File.Exists(resolvedDropPath))
            {
                var fromResolver = ResolveImagePath(resolvedDropPath);
                if (!string.IsNullOrWhiteSpace(fromResolver))
                {
                    resolvedDropPath = fromResolver;
                }
            }

            // Verifica se é uma imagem
            var ext = Path.GetExtension(resolvedDropPath).ToLower();
            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".bmp" && ext != ".tga" && ext != ".dds")
            {
                TxtStatus.Text = "⚠️ Arquivo de imagem inválido";
                return;
            }

            // UX: Drop no canvas cria uma nova camada (estilo Photoshop).
            // Para aplicar em controle selecionado, use Ctrl + Drop.
            bool applyToSelected = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);

            if (applyToSelected && _isBackgroundSelected)
            {
                string relPath = GetRelativeImagePath(resolvedDropPath);
                _currentSkin.Background = relPath;
                PropBackground.Text = relPath;
                ClearImageResolutionCache();
                LoadBackgroundImage();
                UpdatePropertiesPanel();
                TxtStatus.Text = $"🖼️ Imagem aplicada no background: {Path.GetFileName(relPath)}";
                return;
            }

            if (applyToSelected && _selectedControl != null)
            {
                if (_selectedControl.IsLocked)
                {
                    TxtStatus.Text = $"⚠️ Controle '{_selectedControl.Name}' está travado";
                    return;
                }

                string oldValue = _selectedControl.ImageNormal ?? "";
                string newValue = GetRelativeImagePath(resolvedDropPath);
                if (!string.Equals(oldValue, newValue, StringComparison.OrdinalIgnoreCase))
                {
                    var cmdApplyImage = new ChangePropertyCommand(_selectedControl, "ImageNormal", oldValue, newValue);
                    _cmdManager.ExecuteCommand(cmdApplyImage);
                    UpdateUndoRedoButtons();
                    ClearImageResolutionCache();
                    RefreshUI();
                    UpdatePropertiesPanel();
                }

                TxtStatus.Text = $"🖼️ Imagem aplicada em {_selectedControl.Name}";
                return;
            }
            
            // Tenta obter dimensões da imagem
            int width = 100;
            int height = 100;
            try
            {
                var imgSource = Services.ImageLoaderService.Load(resolvedDropPath);
                if (imgSource != null)
                {
                    width = (int)imgSource.Width;
                    height = (int)imgSource.Height;
                }
                
                // Limite razoável para evitar imagens gigantes acidentais
                // if (width > 2000) width = 2000;
                // if (height > 2000) height = 2000;
            }
            catch
            {
                // Fallback dimensions
            }
            
            var fileName = Path.GetFileName(resolvedDropPath);
            var baseName = Path.GetFileNameWithoutExtension(fileName);
            
            // Gera nome único
            int counter = 1;
            string controlName = baseName;
            while (_currentSkin.Controls.Any(c => c.Name == controlName))
            {
                controlName = $"{baseName}{counter++}";
            }
            
            var newControl = new ControlData
            {
                Name = controlName,
                X = (int)dropPos.X,
                Y = (int)dropPos.Y,
                Width = width,
                Height = height,
                ImageNormal = GetRelativeImagePath(resolvedDropPath),
                ControlType = "IMAGEPICTURE"
            };
            
            if (ChkSnapping.IsChecked == true)
            {
                newControl.X = (int)(Math.Round(newControl.X / (double)GRID_SIZE) * GRID_SIZE);
                newControl.Y = (int)(Math.Round(newControl.Y / (double)GRID_SIZE) * GRID_SIZE);
            }
            
            var cmd = new AddControlCommand(_currentSkin.Controls, newControl);
            _cmdManager.ExecuteCommand(cmd);
            UpdateUndoRedoButtons();

            if (_currentMode == EditorMode.Interface)
            {
                AppendImagePictureToXmlEditor(newControl);
            }
            
            RefreshUI();
            
            _selectedControl = newControl;
            _isBackgroundSelected = false;
            UpdateSelectionVisual();
            UpdatePropertiesPanel();
            
            TxtStatus.Text = $"✅ Camada '{controlName}' criada ({fileName}). Dica: Ctrl+Drop aplica no item selecionado.";
        }

        private void AppendImagePictureToXmlEditor(ControlData control)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtXmlEditor.Text))
                {
                    return;
                }

                int startIndex = TxtXmlEditor.Text.IndexOf('<');
                if (startIndex < 0) return;

                var xmlText = TxtXmlEditor.Text.Substring(startIndex);
                var xdoc = XDocument.Parse(xmlText);
                var root = xdoc.Root;
                if (root == null) return;

                bool alreadyExists = root.Elements().Any(x =>
                    string.Equals(GetXmlAttr(x, "Name", "name"), control.Name, StringComparison.OrdinalIgnoreCase));
                if (alreadyExists) return;

                var newElement = new XElement("IMAGEPICTURE",
                    new XAttribute("Name", control.Name),
                    new XAttribute("x", control.X),
                    new XAttribute("y", control.Y),
                    new XAttribute("Width", control.Width),
                    new XAttribute("Height", control.Height),
                    new XElement("Resource",
                        new XElement("FrameImage",
                            new XAttribute("FileName", control.ImageNormal ?? ""),
                            new XAttribute("Frames", "0")
                        )
                    )
                );

                root.Add(newElement);

                _isUpdatingXmlFromCode = true;
                TxtXmlEditor.Text = xdoc.ToString();
                _isUpdatingXmlFromCode = false;
            }
            catch
            {
                _isUpdatingXmlFromCode = false;
            }
        }

        private static string GetXmlAttr(XElement element, params string[] names)
        {
            foreach (var name in names)
            {
                var attr = element.Attribute(name);
                if (attr != null)
                {
                    return attr.Value;
                }
            }
            return "";
        }




        private void CmbState_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
             if (!_isInitialized) return;
             RefreshUI();
        }

        private void ChkLabelNoBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized) return;
            RefreshUI();
            TxtStatus.Text = ChkLabelNoBox.IsChecked == true
                ? "Visual de labels: sem caixa"
                : "Visual de labels: com caixa";
        }

        private void ExecuteAlignment(Commands.AlignmentType type)
        {
            var controlsToAlign = new List<ControlData>();
            
            // Prefer multi-selection, fall back to single selection
            if (_selectedControls.Count > 0)
            {
                controlsToAlign.AddRange(_selectedControls);
            }
            else if (_selectedControl != null)
            {
                controlsToAlign.Add(_selectedControl);
            }
            else
            {
                return;
            }
            
            // Check for locked controls? Usually alignment should probably skip locked controls or fail?
            // Ideally, we filter out locked controls.
            controlsToAlign = controlsToAlign.Where(c => !c.IsLocked).ToList();
            if (controlsToAlign.Count == 0) return;

            var cmd = new Commands.AlignControlsCommand(
                controlsToAlign, 
                type, 
                _currentSkin.Config.WindowWidth, 
                _currentSkin.Config.WindowHeight);
            
            _cmdManager.ExecuteCommand(cmd);
            UpdateUndoRedoButtons();
            RefreshUI();
            TxtStatus.Text = $"Alinhamento aplicado: {type}";
        }

        private void BtnAlignLeft_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.Left);
        private void BtnAlignCenterX_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.CenterHorizontal);
        private void BtnAlignRight_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.Right);
        private void BtnDistributeH_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.DistributeHorizontal);

        private void BtnAlignTop_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.Top);
        private void BtnAlignCenterY_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.CenterVertical);
        private void BtnAlignBottom_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.Bottom);
        private void BtnDistributeV_Click(object sender, RoutedEventArgs e) => ExecuteAlignment(Commands.AlignmentType.DistributeVertical);

        // --- Interação com Background (Simplificada) ---

        private void BtnSelectBackgroundFromExplorer_Click(object sender, RoutedEventArgs e)
        {
            _isBackgroundSelected = true;
            _selectedControl = null;
            _selectedControls.Clear();
            UpdateSelectionVisual();
            UpdatePropertiesPanel();
            TxtStatus.Text = T("status_bg_selected");
        }
        
        private void ImgBackground_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Seleciona o background
            _isBackgroundSelected = true;
            _selectedControl = null;
            
            // Arma estado para iniciar drag apenas após mover acima do limiar
            _isBackgroundMouseDown = true;
            _isDraggingBackground = false;
            _backgroundClickPosition = e.GetPosition(InfiniteCanvas);
            _originalBackgroundMargin = ImgBackground.Margin;
            
            ImgBackground.CaptureMouse();
            e.Handled = true;
            
            UpdateSelectionVisual();
            UpdatePropertiesPanel();
            TxtStatus.Text = T("status_bg_selected");
        }

        private void ImgBackground_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isBackgroundMouseDown || e.LeftButton != MouseButtonState.Pressed)
            {
                return;
            }

            var currentPos = e.GetPosition(InfiniteCanvas);
            double deltaX = currentPos.X - _backgroundClickPosition.X;
            double deltaY = currentPos.Y - _backgroundClickPosition.Y;

            if (!_isDraggingBackground)
            {
                if (Math.Abs(deltaX) < BACKGROUND_DRAG_THRESHOLD && Math.Abs(deltaY) < BACKGROUND_DRAG_THRESHOLD)
                {
                    return;
                }

                _isDraggingBackground = true;
            }

            ImgBackground.Margin = new Thickness(
                _originalBackgroundMargin.Left + deltaX,
                _originalBackgroundMargin.Top + deltaY,
                _originalBackgroundMargin.Right - deltaX,
                _originalBackgroundMargin.Bottom - deltaY
            );
            
            TxtStatus.Text = string.Format(T("status_bg_drag"), deltaX, deltaY);
        }

        private void ImgBackground_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isBackgroundMouseDown)
            {
                return;
            }

            _isBackgroundMouseDown = false;
            ImgBackground.ReleaseMouseCapture();
            bool dragged = _isDraggingBackground;

            if (dragged && ImgBackground.Margin != _originalBackgroundMargin)
            {
                var cmd = new MoveBackgroundCommand(ImgBackground, _originalBackgroundMargin, ImgBackground.Margin);
                _cmdManager.ExecuteCommand(cmd);
                UpdateUndoRedoButtons();
            }

            _isDraggingBackground = false;
            TxtStatus.Text = dragged ? T("status_bg_positioned") : T("status_bg_selected");
        }



        private void BtnReloadRoot_Click(object sender, RoutedEventArgs e)
        {
            LoadAssets();
            RefreshUI();
            TxtStatus.Text = $"🔃 Pasta recarregada: {_imageRootPath}";
        }

        private void BtnChangeRoot_Click(object sender, RoutedEventArgs e)
        {
             // Em .NET 8 WPF, podemos usar OpenFolderDialog
             var dlg = new OpenFolderDialog
             { 
                 Title = "Selecione a pasta raiz de imagens e arquivos",
                 Multiselect = false
             };
             
             if (dlg.ShowDialog() == true)
             {
                 _imageRootPath = dlg.FolderName;
                 ClearImageResolutionCache();
                 TxtImageRoot.Text = _imageRootPath;
                 
                 // Procura por skin.xml na nova pasta
                 var skinXmlPath = Path.Combine(_imageRootPath, "skin.xml");
                 if (File.Exists(skinXmlPath))
                 {
                     _skinPath = skinXmlPath;
                     LoadSkin(); // Recarrega o skin da nova pasta
                     TxtStatus.Text = $"✅ Pasta raiz alterada e skin.xml carregado: {_imageRootPath}";
                 }
                 else
                 {
                     // Só atualiza os assets, mantém o skin atual
                     LoadAssets();
                     RefreshUI();
                     TxtStatus.Text = $"⚠️ Pasta raiz alterada (sem skin.xml): {_imageRootPath}";
                 }
             }
        }
        
        // --- Import / Export ---
        
        private void BtnExportComponent_Click(object sender, RoutedEventArgs e)
        {
            var controlsToExport = new List<ControlData>();
            
            if (_selectedControls.Count > 0) controlsToExport.AddRange(_selectedControls);
            else if (_selectedControl != null) controlsToExport.Add(_selectedControl);
            
            if (controlsToExport.Count == 0)
            {
                MessageBox.Show("Selecione pelo menos um controle para exportar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Patcher Component (*.pwc)|*.pwc",
                FileName = "MeuComponente.pwc",
                InitialDirectory = _interfacesFolder
            };
            
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    // Determina bounds para normalizar posições (opcional, mas bom pra reutilização)
                    int minX = controlsToExport.Min(c => c.X);
                    int minY = controlsToExport.Min(c => c.Y);
                    
                    var pkg = new Models.ComponentPackage
                    {
                        Name = Path.GetFileNameWithoutExtension(dlg.FileName),
                        Description = $"Exported {controlsToExport.Count} controls",
                        Author = Environment.UserName,
                        Controls = controlsToExport.Select(c => new ControlData
                        {
                            Name = c.Name,
                            X = c.X - minX, // Salva relativo à origem do grupo
                            Y = c.Y - minY,
                            Width = c.Width,
                            Height = c.Height,
                            ImageNormal = c.ImageNormal,
                            ImageHover = c.ImageHover,
                            ImagePressed = c.ImagePressed,
                            ImageDisabled = c.ImageDisabled,
                            IsVisible = c.IsVisible,
                            IsLocked = c.IsLocked
                        }).ToList()
                    };
                    
                    Services.ComponentService.SaveComponent(pkg, dlg.FileName);
                    TxtStatus.Text = $"✅ Componente exportado: {dlg.FileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao exportar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnImportComponent_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Patcher Component (*.pwc)|*.pwc",
                InitialDirectory = _interfacesFolder
            };
            
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    var pkg = Services.ComponentService.LoadComponent(dlg.FileName);
                    
                    // Onde inserir? No centro da tela ou posição do mouse? Centro por enquanto.
                    int centerX = _currentSkin.Config.WindowWidth / 2;
                    int centerY = _currentSkin.Config.WindowHeight / 2;
                    
                    // Calcula centro do componente (bounds)
                    if (pkg.Controls.Count > 0)
                    {
                        int compWidth = pkg.Controls.Max(c => c.X + c.Width) - pkg.Controls.Min(c => c.X);
                        int compHeight = pkg.Controls.Max(c => c.Y + c.Height) - pkg.Controls.Min(c => c.Y);
                        
                        int startX = centerX - (compWidth / 2);
                        int startY = centerY - (compHeight / 2);
                        
                        var newControls = new List<ControlData>();
                        
                        foreach(var templateCtrl in pkg.Controls)
                        {
                            // Cria novo controle evitando colisões de nome
                            string newName = templateCtrl.Name;
                            int counter = 1;
                            while (_currentSkin.Controls.Any(c => c.Name == newName))
                            {
                                newName = $"{templateCtrl.Name}_{counter++}";
                            }
                            
                            var newCtrl = new ControlData
                            {
                                Name = newName,
                                X = startX + templateCtrl.X,
                                Y = startY + templateCtrl.Y,
                                Width = templateCtrl.Width,
                                Height = templateCtrl.Height,
                                ImageNormal = templateCtrl.ImageNormal,
                                ImageHover = templateCtrl.ImageHover,
                                ImagePressed = templateCtrl.ImagePressed,
                                ImageDisabled = templateCtrl.ImageDisabled,
                                IsVisible = templateCtrl.IsVisible,
                                IsLocked = templateCtrl.IsLocked
                            };
                            
                            newControls.Add(newCtrl);
                        }
                        
                        // Use Command for Undo support
                        var cmd = new Commands.AddMultipleControlsCommand(_currentSkin.Controls, newControls);
                        _cmdManager.ExecuteCommand(cmd);
                        
                        UpdateUndoRedoButtons();
                        
                        // Seleciona os novos controles
                        _selectedControls.Clear();
                        _selectedControls.AddRange(newControls);
                        _selectedControl = newControls.FirstOrDefault();
                        
                        UpdateSelectionVisual();
                        UpdatePropertiesPanel();
                        RefreshUI(); // Atualiza toda a UI
                        // Adicionar suporte a Undo seria bom (AddMultipleControlsCommand?)
                        
                        TxtStatus.Text = $"✅ Componente importado: {pkg.Name} ({newControls.Count} itens)";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao importar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        
        // --- Resize Handles ---
        
        private void ResizeHandle_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_selectedControl == null || sender is not Shapes.Rectangle handle) return;
            
            _isResizing = true;
            _resizeHandle = handle.Tag as string ?? "";
            _resizeStartPos = e.GetPosition(MainCanvas);
            
            // Salva estado original para undo
            _originalWidth = _selectedControl.Width;
            _originalHeight = _selectedControl.Height;
            _originalX = _selectedControl.X;
            _originalY = _selectedControl.Y;
            
            handle.CaptureMouse();
            e.Handled = true;
            
            TxtStatus.Text = $"Redimensionando: {_selectedControl.Name}";
        }
        
        private void ResizeHandle_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isResizing || _selectedControl == null) return;
            
            var currentPos = e.GetPosition(MainCanvas);
            double deltaX = currentPos.X - _resizeStartPos.X;
            double deltaY = currentPos.Y - _resizeStartPos.Y;
            
            int newWidth = _originalWidth;
            int newHeight = _originalHeight;
            int newX = _originalX;
            int newY = _originalY;
            
            // Calcula novas dimensões baseado no handle sendo arrastado
            switch (_resizeHandle)
            {
                case "TopLeft":
                    newX = _originalX + (int)deltaX;
                    newY = _originalY + (int)deltaY;
                    newWidth = _originalWidth - (int)deltaX;
                    newHeight = _originalHeight - (int)deltaY;
                    break;
                case "TopRight":
                    newY = _originalY + (int)deltaY;
                    newWidth = _originalWidth + (int)deltaX;
                    newHeight = _originalHeight - (int)deltaY;
                    break;
                case "BottomLeft":
                    newX = _originalX + (int)deltaX;
                    newWidth = _originalWidth - (int)deltaX;
                    newHeight = _originalHeight + (int)deltaY;
                    break;
                case "BottomRight":
                    newWidth = _originalWidth + (int)deltaX;
                    newHeight = _originalHeight + (int)deltaY;
                    break;
            }
            
            // Aplica snapping se ativado
            if (ChkSnapping.IsChecked == true)
            {
                newX = (int)(Math.Round(newX / (double)GRID_SIZE) * GRID_SIZE);
                newY = (int)(Math.Round(newY / (double)GRID_SIZE) * GRID_SIZE);
                newWidth = (int)(Math.Round(newWidth / (double)GRID_SIZE) * GRID_SIZE);
                newHeight = (int)(Math.Round(newHeight / (double)GRID_SIZE) * GRID_SIZE);
            }
            
            // Garante dimensões mínimas
            if (newWidth < 10) newWidth = 10;
            if (newHeight < 10) newHeight = 10;
            
            // Atualiza visualmente (sem comitar ainda)
            SelectionBox.Width = newWidth;
            SelectionBox.Height = newHeight;
            Canvas.SetLeft(SelectionBox, newX);
            Canvas.SetTop(SelectionBox, newY);
            
            // Atualiza o border do controle também
            var border = MainCanvas.Children.OfType<Border>().FirstOrDefault(b => b.Tag == _selectedControl);
            if (border != null)
            {
                border.Width = newWidth;
                border.Height = newHeight;
                Canvas.SetLeft(border, newX);
                Canvas.SetTop(border, newY);
            }
            
            TxtStatus.Text = $"W: {newWidth}, H: {newHeight}";
        }
        
        private void ResizeHandle_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isResizing || _selectedControl == null) return;
            
            _isResizing = false;
            
            if (sender is Shapes.Rectangle handle)
            {
                handle.ReleaseMouseCapture();
            }
            
            var currentPos = e.GetPosition(MainCanvas);
            double deltaX = currentPos.X - _resizeStartPos.X;
            double deltaY = currentPos.Y - _resizeStartPos.Y;
            
            int finalWidth = _originalWidth;
            int finalHeight = _originalHeight;
            int finalX = _originalX;
            int finalY = _originalY;
            
            // Calcula dimensões finais
            switch (_resizeHandle)
            {
                case "TopLeft":
                    finalX = _originalX + (int)deltaX;
                    finalY = _originalY + (int)deltaY;
                    finalWidth = _originalWidth - (int)deltaX;
                    finalHeight = _originalHeight - (int)deltaY;
                    break;
                case "TopRight":
                    finalY = _originalY + (int)deltaY;
                    finalWidth = _originalWidth + (int)deltaX;
                    finalHeight = _originalHeight - (int)deltaY;
                    break;
                case "BottomLeft":
                    finalX = _originalX + (int)deltaX;
                    finalWidth = _originalWidth - (int)deltaX;
                    finalHeight = _originalHeight + (int)deltaY;
                    break;
                case "BottomRight":
                    finalWidth = _originalWidth + (int)deltaX;
                    finalHeight = _originalHeight + (int)deltaY;
                    break;
            }
            
            // Aplica snapping
            if (ChkSnapping.IsChecked == true)
            {
                finalX = (int)(Math.Round(finalX / (double)GRID_SIZE) * GRID_SIZE);
                finalY = (int)(Math.Round(finalY / (double)GRID_SIZE) * GRID_SIZE);
                finalWidth = (int)(Math.Round(finalWidth / (double)GRID_SIZE) * GRID_SIZE);
                finalHeight = (int)(Math.Round(finalHeight / (double)GRID_SIZE) * GRID_SIZE);
            }
            
            // Garante dimensões mínimas
            if (finalWidth < 10) finalWidth = 10;
            if (finalHeight < 10) finalHeight = 10;
            
            // Se houve mudança real, aplica com comando
            bool changed = finalWidth != _originalWidth || finalHeight != _originalHeight || 
                          finalX != _originalX || finalY != _originalY;
            
            if (changed)
            {
                // Aplica mudanças usando comandos para undo/redo
                if (finalX != _originalX)
                {
                    var cmdX = new Commands.ChangePropertyCommand(_selectedControl, "X", _originalX, finalX);
                    _cmdManager.ExecuteCommand(cmdX);
                }
                if (finalY != _originalY)
                {
                    var cmdY = new Commands.ChangePropertyCommand(_selectedControl, "Y", _originalY, finalY);
                    _cmdManager.ExecuteCommand(cmdY);
                }
                if (finalWidth != _originalWidth)
                {
                    var cmdW = new Commands.ChangePropertyCommand(_selectedControl, "Width", _originalWidth, finalWidth);
                    _cmdManager.ExecuteCommand(cmdW);
                }
                if (finalHeight != _originalHeight)
                {
                    var cmdH = new Commands.ChangePropertyCommand(_selectedControl, "Height", _originalHeight, finalHeight);
                    _cmdManager.ExecuteCommand(cmdH);
                }
                
                UpdateUndoRedoButtons();
                TxtStatus.Text = $"✅ Redimensionado: {finalWidth}x{finalHeight}";
            }
            
            // Atualiza UI
            RefreshUI();
        }

        // ===== INTERFACE MODE: File Browser =====
        
        private void LoadInterfaceFiles()
        {
            try
            {
                if (string.IsNullOrEmpty(_interfacesFolder) || !Directory.Exists(_interfacesFolder))
                    return;

                _allInterfaceFiles = Directory.GetFiles(_interfacesFolder, "*.xml", SearchOption.AllDirectories)
                    .Select(f => Path.GetRelativePath(_interfacesFolder, f))
                    .OrderBy(f => f)
                    .ToList();

                _filteredInterfaceFiles = new List<string>(_allInterfaceFiles);
                LstInterfaceFiles.ItemsSource = _filteredInterfaceFiles;

                TxtStatus.Text = $"✅ {_allInterfaceFiles.Count} arquivo(s) XML carregado(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar arquivos XML: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearchInterfaces_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            FilterInterfaceFiles();
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtSearchInterfaces.Text = "";
        }

        private void FilterInterfaceFiles()
        {
            var searchText = TxtSearchInterfaces.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                _filteredInterfaceFiles = new List<string>(_allInterfaceFiles);
            }
            else
            {
                _filteredInterfaceFiles = _allInterfaceFiles
                    .Where(f => f.ToLower().Contains(searchText))
                    .ToList();
            }

            LstInterfaceFiles.ItemsSource = null;
            LstInterfaceFiles.ItemsSource = _filteredInterfaceFiles;

            TxtStatus.Text = $"🔍 {_filteredInterfaceFiles.Count} de {_allInterfaceFiles.Count} arquivo(s)";
        }

        private void LstInterfaceFiles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstInterfaceFiles.SelectedItem is string selectedFile)
            {
                LoadInterfaceXml(selectedFile);
            }
        }

        private void LoadInterfaceXml(string relativeXmlPath)
        {
            try
            {
                var fullPath = Path.Combine(_interfacesFolder, relativeXmlPath);
                
                if (!File.Exists(fullPath))
                {
                    MessageBox.Show($"Arquivo não encontrado: {fullPath}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Lê o conteúdo bruto para o editor (Simultaneous Editing)
                _isUpdatingXmlFromCode = true;
                TxtXmlEditor.Text = File.ReadAllText(fullPath);
                _isUpdatingXmlFromCode = false;

                // Parser XML para Perfect World Interface
                var format = new Services.PerfectWorldUIFormat();
                if (format.CanParse(fullPath))
                {
                    var doc = format.LoadFromString(TxtXmlEditor.Text, fullPath);
                    
                    // Atualiza modelo atual
                    _currentSkin.Controls.Clear();
                    _currentSkin.Config.WindowWidth = doc.Width;
                    _currentSkin.Config.WindowHeight = doc.Height;
                    if (!string.IsNullOrWhiteSpace(doc.Background))
                    {
                        _currentSkin.Background = doc.Background;
                    }
                    
                    // Se o documento tiver controles, adiciona
                    foreach (var ctrl in doc.Controls)
                    {
                        _currentSkin.Controls.Add(ctrl);
                    }
                    
                    // Update UI state
                    _selectedControl = null;
                    _selectedControls.Clear();
                    _isBackgroundSelected = false;
                    ClearImageResolutionCache();
                    
                    RefreshUI();
                    
                    TxtStatus.Text = $"📄 Interface carregada: {relativeXmlPath} ({_currentSkin.Controls.Count} controles)";
                    
                    // Atualiza configuração
                    _config.CurrentInterfaceFile = relativeXmlPath;
                    ConfigService.Save(_config);
                }
                else
                {
                     TxtStatus.Text = $"⚠️ Formato não reconhecido ou inválido: {relativeXmlPath}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar XML: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool _isUpdatingXmlFromCode = false;
        private void TxtXmlEditor_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdatingXmlFromCode) return;
            _xmlPreviewTimer.Stop();
            _xmlPreviewTimer.Start();
            TxtStatus.Text = "⌛ Atualizando preview XML...";
        }

        private void XmlPreviewTimer_Tick(object? sender, EventArgs e)
        {
            _xmlPreviewTimer.Stop();
            ApplyXmlEditorPreview();
        }

        private void ApplyXmlEditorPreview()
        {
            if (_isUpdatingXmlFromCode) return;

            try
            {
                var format = new Services.PerfectWorldUIFormat();
                var parsed = format.LoadFromString(TxtXmlEditor.Text, _config.CurrentInterfaceFile ?? "");

                _isApplyingXmlEditorPreview = true;
                _currentSkin.Controls.Clear();
                _currentSkin.Controls.AddRange(parsed.Controls);
                _currentSkin.Config.WindowWidth = parsed.Width;
                _currentSkin.Config.WindowHeight = parsed.Height;
                if (!string.IsNullOrWhiteSpace(parsed.Background))
                {
                    _currentSkin.Background = parsed.Background;
                }

                if (_selectedControl != null && !_currentSkin.Controls.Contains(_selectedControl))
                {
                    _selectedControl = null;
                    _selectedControls.Clear();
                }

                ClearImageResolutionCache();
                RefreshUI();
                TxtStatus.Text = $"⚡ Preview XML atualizado ({_currentSkin.Controls.Count} controles)";
            }
            catch
            {
                TxtStatus.Text = "⚠️ Código XML inválido...";
            }
            finally
            {
                _isApplyingXmlEditorPreview = false;
            }
        }

        // --- Toggle Handlers (Lock & Visibility) ---

        private void BtnToggleLock_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Primitives.ToggleButton btn && btn.DataContext is ControlData ctrl)
            {
                ctrl.IsLocked = btn.IsChecked == true;
                e.Handled = true;
            }
        }

        private void BtnToggleVisibility_Click(object sender, RoutedEventArgs e)
        {
             if (sender is System.Windows.Controls.Primitives.ToggleButton btn && btn.DataContext is ControlData ctrl)
            {
                ctrl.IsVisible = btn.IsChecked == true;
                RefreshUI();
                e.Handled = true;
            }
        }

        // --- Layer Reordering (Drag & Drop) ---
        
        private Point _startPoint;
        private bool _isDraggingLayer;

        private void TvControls_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(null);
            _isDraggingLayer = false;
        }

        private void TvControls_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && !_isDraggingLayer)
            {
                var diff = _startPoint - e.GetPosition(null);
                if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                    Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    var treeView = sender as System.Windows.Controls.TreeView;
                    var treeViewItem = FindVisualParent<TreeViewItem>((DependencyObject)e.OriginalSource);

                    if (treeViewItem == null || treeView == null) return;
                    
                    if (IsOverToggleButton((DependencyObject)e.OriginalSource)) return;

                    _isDraggingLayer = true;
                    var contact = (ControlData)treeView.ItemContainerGenerator.ItemFromContainer(treeViewItem);
                    
                    if (contact != null)
                    {
                        System.Windows.DataObject dragData = new System.Windows.DataObject("ControlLayer", contact);
                        DragDrop.DoDragDrop(treeViewItem, dragData, DragDropEffects.Move);
                    }
                    _isDraggingLayer = false;
                }
            }
        }

        private bool IsOverToggleButton(DependencyObject obj)
        {
            var btn = FindVisualParent<System.Windows.Controls.Primitives.ToggleButton>(obj);
            return btn != null;
        }

        private void TvControls_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("ControlLayer"))
            {
                 var droppedData = e.Data.GetData("ControlLayer") as ControlData;
                 var targetItem = FindVisualParent<TreeViewItem>((DependencyObject)e.OriginalSource);
                 
                 if (targetItem != null && droppedData != null)
                 {
                     var target = targetItem.DataContext as ControlData;
                     
                     if (target != null && droppedData != target)
                     {
                         int oldIndex = _currentSkin.Controls.IndexOf(droppedData);
                         int newIndex = _currentSkin.Controls.IndexOf(target);
                         
                         if (oldIndex != -1 && newIndex != -1)
                         {
                             var cmd = new Commands.ReorderControlCommand(_currentSkin.Controls, droppedData, newIndex);
                             _cmdManager.ExecuteCommand(cmd);
                             UpdateUndoRedoButtons();
                             RefreshUI();
                             // TvControls.SelectedItem = droppedData; // TODO: Sync selection
                         }
                     }
                 }
            }
        }
        
        private static T FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = System.Windows.Media.VisualTreeHelper.GetParent(child);
            if (parentObject == null) return null;
            if (parentObject is T parent) return parent;
            return FindVisualParent<T>(parentObject);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
{
    // Ignore if typing in a TextBox
    if (Keyboard.FocusedElement is TextBox) return;

    bool isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
    bool isShift = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;

    // Shortcuts
    if (e.Key == Key.F1)
    {
        BtnHelp_Click(sender, e);
        e.Handled = true;
    }
    else if (isCtrl && e.Key == Key.Z)
    {
        BtnUndo_Click(sender, e);
        e.Handled = true;
    }
    else if (isCtrl && e.Key == Key.Y)
    {
        BtnRedo_Click(sender, e);
        e.Handled = true;
    }
    else if (isCtrl && e.Key == Key.S)
    {
        BtnSave_Click(sender, e);
        e.Handled = true;
    }
    else if (e.Key == Key.Delete)
    {
        BtnDeleteControl_Click(sender, e);
        e.Handled = true;
    }
    // Nudge Controls (Arrow Keys)
    else if (e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Up || e.Key == Key.Down)
    {
        NudgeSelectedControls(e.Key, isShift ? 10 : 1);
        e.Handled = true;
    }
}

    private void NudgeSelectedControls(Key key, int amount)
    {
        if (_selectedControls.Count == 0) return;

        int dx = 0;
        int dy = 0;

        switch (key)
        {
            case Key.Left: dx = -amount; break;
            case Key.Right: dx = amount; break;
            case Key.Up: dy = -amount; break;
            case Key.Down: dy = amount; break;
        }
        
        // 1. Capture Start Positions
        var startPositions = _selectedControls.Select(c => (c.X, c.Y)).ToList();

        // 2. Create Command (Command will execute the move)
        var cmd = new MultiMoveCommand(_selectedControls, startPositions, dx, dy);
        
        // 3. Execute Control via Manager (Adds to Undo Stack)
        _cmdManager.ExecuteCommand(cmd);

        // 4. Update UI
        RefreshUI();
        UpdatePropertiesPanel();
        UpdateUndoRedoButtons();
    }
    }
}
