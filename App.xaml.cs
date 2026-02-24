using System.Configuration;
using System.Data;
using System.Windows;
using PatcherEditor.Windows;

namespace PatcherEditor;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Define modo de shutdown explícito para não fechar ao fechar a janela de seleção
        this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

        // Mostra tela de seleção de modo
        var modeSelection = new ModeSelectionWindow();
        var result = modeSelection.ShowDialog();
        
        if (result == true)
        {
            try
            {
                var mainWindow = new MainWindow(
                    modeSelection.SelectedMode, 
                    modeSelection.SelectedRecentProject,
                    modeSelection.Config,
                    modeSelection.SkinFilePath,
                    modeSelection.InterfacesFolder,
                    modeSelection.SurfacesFolder,
                    modeSelection.SelectedInterfaceFile);
                
                // Define como janela principal
                this.MainWindow = mainWindow;
                mainWindow.Show();
                
                // Agora pode fechar quando a janela principal fechar
                this.ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERRO CRÍTICO ao iniciar aplicação:\n\n{ex.Message}\n\nStack:\n{ex.StackTrace}", 
                               "Erro Fatal", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
        else
        {
            // Usuário cancelou, fecha aplicação
            Shutdown();
        }
    }
}
