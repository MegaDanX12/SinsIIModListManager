using SinsIIModListManager.ViewModels;
using SinsIIModListManager.Views;
using System.Windows;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to create a new preset.
    /// </summary>
    public class NewPresetCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Main viewmodel.
        /// </summary>
        private readonly MainViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="NewPresetCommand"/>.
        /// </summary>
        /// <param name="vm">Main viewmodel.</param>
        public NewPresetCommand(MainViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            AddPresetWindow window = new();
            if (window.ShowDialog() is true)
            {
                NewPresetViewmodel vm = (NewPresetViewmodel)window.DataContext;
                if (!_vm.Presets.Any(preset => preset.PresetName == vm.NewPresetName))
                {
                    _vm.Presets.Add(vm.NewPreset!);
                    MainWindow win = Application.Current.Windows.OfType<MainWindow>().Single();
                    win.PresetsCombobox.SelectedIndex = win.PresetsCombobox.Items.Count - 1;
                }
                else
                {
                    _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}