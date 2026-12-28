using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SinsIIModListManager.Views
{
    /// <summary>
    /// Logica di interazione per SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            Loaded += SettingsWindow_Loaded;
        }

        private void SettingsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SettingsViewmodel vm = (SettingsViewmodel)DataContext;
            vm.Messenger.Register<SettingsWindow, CloseWindowMessage>(this, (_, message) =>
            {
                DialogResult = message.Result;
                Close();
            });
            Log.Debug($"Registered {nameof(SettingsWindow)} as recipient of message {nameof(CloseWindowMessage)} on the messenger {nameof(vm.Messenger)} in class {nameof(PresetSelectionViewmodel)}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}