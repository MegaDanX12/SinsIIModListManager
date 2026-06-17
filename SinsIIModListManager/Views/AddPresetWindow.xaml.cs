using System.Windows;

namespace SinsIIModListManager.Views
{
    /// <summary>
    /// Logica di interazione per AddPresetWindow.xaml
    /// </summary>
    public partial class AddPresetWindow : Window
    {
        public AddPresetWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}