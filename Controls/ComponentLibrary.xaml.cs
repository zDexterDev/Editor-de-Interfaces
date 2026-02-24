using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PatcherEditor.Services;

namespace PatcherEditor.Controls
{
    public partial class ComponentLibrary : System.Windows.Controls.UserControl
    {
        private System.Collections.Generic.List<TemplateInfo> _allTemplates;

        public ComponentLibrary()
        {
            InitializeComponent();
            LoadTemplates();
        }

        private void LoadTemplates()
        {
            _allTemplates = ControlTemplateService.GetTemplates();
            ItemsTemplates.ItemsSource = _allTemplates;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var filter = TxtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(filter))
            {
                ItemsTemplates.ItemsSource = _allTemplates;
            }
            else
            {
                ItemsTemplates.ItemsSource = _allTemplates.Where(t => t.Name.ToLower().Contains(filter) || t.Description.ToLower().Contains(filter));
            }
        }

        private void Template_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is TemplateInfo template)
            {
                // Inicia Drag & Drop
                // Passamos o TIPO do controle
                DragDrop.DoDragDrop(border, template.Type.ToString(), DragDropEffects.Copy);
            }
        }
    }
}
