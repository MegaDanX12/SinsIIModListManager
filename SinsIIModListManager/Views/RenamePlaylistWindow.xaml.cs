using Serilog;
using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Windows;
using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager.Views
{
    /// <summary>
    /// Logica di interazione per RenamePlaylistWindow.xaml
    /// </summary>
    public partial class RenamePlaylistWindow : Window
    {
        public RenamePlaylistWindow()
        {
            InitializeComponent();
            Loaded += RenamePlaylistWindow_Loaded;
        }

        private void RenamePlaylistWindow_Loaded(object sender, RoutedEventArgs e)
        {
            NewPresetViewmodel vm = (NewPresetViewmodel)DataContext;
            vm.Messenger.Register<RenamePlaylistWindow, CloseWindowMessage>(this, (_, message) =>
            {
                DialogResult = message.Result;
                Close();
            });
            Log.Debug($"Registered {nameof(RenamePlaylistWindow)} as recipient of message {nameof(CloseWindowMessage)} on the messenger {nameof(vm.Messenger)} in class {nameof(NewPresetViewmodel)}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
