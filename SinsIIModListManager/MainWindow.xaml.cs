using SinsIIModListManager.Models;
using SinsIIModListManager.ViewModels;
using System.Windows;

namespace SinsIIModListManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PresetsCombobox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            MainViewmodel vm = (MainViewmodel)DataContext;
            vm.ActiveModPreset = (ModPreset)PresetsCombobox.SelectedItem;
        }
    }
}