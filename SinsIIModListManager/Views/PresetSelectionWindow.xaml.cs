using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Windows;

namespace SinsIIModListManager.Views
{
    /// <summary>
    /// Logica di interazione per PresetSelectionWindow.xaml
    /// </summary>
    public partial class PresetSelectionWindow : Window
    {
        public PresetSelectionWindow()
        {
            InitializeComponent();
            Loaded += PresetSelectionWindow_Loaded;
        }

        private void PresetSelectionWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PresetSelectionViewmodel vm = (PresetSelectionViewmodel)DataContext;
            vm.Messenger.Register<PresetSelectionWindow, CloseWindowMessage>(this, (_, message) =>
            {
                DialogResult = message.Result;
                Close();
            });
            Log.Debug($"Registered {nameof(PresetSelectionWindow)} as recipient of message {nameof(CloseWindowMessage)} on the messenger {nameof(vm.Messenger)} in class {nameof(PresetSelectionViewmodel)}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}