using SinsIIModListManager.Models;
using SinsIIModListManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to remove a preset.
    /// </summary>
    public class RemovePresetCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Main viewmodel.
        /// </summary>
        private readonly MainViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="RemovePresetCommand"/>.
        /// </summary>
        /// <param name="vm">Main viewmodel.</param>
        public RemovePresetCommand(MainViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (MessageBox.Show(Resources.Resources.RemovePresetConfirmationMessageBoxText, Resources.Resources.RemovePresetConfirmationMessageBoxCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
            {
                _vm.Presets.Remove((ModPreset)parameter!);
                _vm.IsPresetChanged = true;
            }
        }
    }
}