using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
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
            Loaded += AddPresetWindow_Loaded;
        }

        private void AddPresetWindow_Loaded(object sender, RoutedEventArgs e)
        {
            NewPresetViewmodel vm = (NewPresetViewmodel)DataContext;
            vm.Messenger.Register<AddPresetWindow, CloseWindowMessage>(this, (_, message) =>
            {
                DialogResult = message.Result;
                Close();
            });
            Log.Debug($"Registered {nameof(AddPresetWindow)} as recipient of message {nameof(CloseWindowMessage)} on the messenger {nameof(vm.Messenger)} in class {nameof(NewPresetViewmodel)}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}