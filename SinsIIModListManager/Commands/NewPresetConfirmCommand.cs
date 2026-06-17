using SinsIIModListManager.ViewModels;
using SinsIIModListManager.Views;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to confirm the creation of a new preset.
    /// </summary>
    public class NewPresetConfirmCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Viewmodel.
        /// </summary>
        private readonly NewPresetViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="NewPresetConfirmCommand"/>.
        /// </summary>
        /// <param name="vm">Viewmodel.</param>
        public NewPresetConfirmCommand(NewPresetViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _vm.NewPreset = new(_vm.NewPresetName!);
            AddPresetWindow window = (AddPresetWindow)parameter!;
            window.DialogResult = true;
            window.Close();
        }
    }
}