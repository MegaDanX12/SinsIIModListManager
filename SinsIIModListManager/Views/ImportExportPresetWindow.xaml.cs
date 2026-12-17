using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Windows;

namespace SinsIIModListManager.Views
{
    /// <summary>
    /// Logica di interazione per ImportPresetWindow.xaml
    /// </summary>
    public partial class ImportExportPresetWindow : Window
    {
        public ImportExportPresetWindow()
        {
            InitializeComponent();
            Loaded += ImportExportPresetWindow_Loaded;
        }

        private void ImportExportPresetWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ImportExportPresetViewmodel vm = (ImportExportPresetViewmodel)DataContext;
            vm.Messenger.Register<ImportExportPresetWindow, CloseWindowMessage>(this, (_, message) =>
            {
                DialogResult = message.Result;
                Close();
            });
            Log.Debug($"Registered {nameof(ImportExportPresetWindow)} as recipient of message {nameof(CloseWindowMessage)} on the messenger {nameof(vm.Messenger)} in class {nameof(ImportExportPresetViewmodel)}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}