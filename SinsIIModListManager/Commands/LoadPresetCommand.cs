using SinsIIModListManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to apply a preset to the currently active mods.
    /// </summary>
    public class LoadPresetCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Main viewmodel.
        /// </summary>
        private readonly MainViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="LoadPresetCommand"/>.
        /// </summary>
        /// <param name="vm">Main viewmodel.</param>
        public LoadPresetCommand(MainViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (MessageBox.Show(Resources.Resources.LoadPresetConfirmationMessageBoxText, Resources.Resources.LoadPresetConfirmationMessageBoxCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
            {
                _vm.ActiveMods = _vm.ActiveModPreset!.PresetMods;
                MainWindow window = Application.Current.Windows.OfType<MainWindow>().Single();
                window.ModsTabControl.SelectedIndex = 0;
                _vm.IsChanged = true;
            }
        }
    }
}