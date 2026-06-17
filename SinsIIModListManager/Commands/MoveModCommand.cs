using SinsIIModListManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to move a mod up or down the list.
    /// </summary>
    public class MoveModCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Main viewmodel.
        /// </summary>
        private readonly MainViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="MoveModCommand"/>.
        /// </summary>
        /// <param name="vm">Main viewmodel.</param>
        public MoveModCommand(MainViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            MainWindow window = Application.Current.Windows.OfType<MainWindow>().Single()!;
            string param = (string)parameter!;
            if (param is "up")
            {
                int selectedModIndex = window.ActiveModsListView.SelectedIndex;
                if (selectedModIndex is not 0)
                {
                    _vm.ActiveMods.Move(selectedModIndex, selectedModIndex - 1);
                    _vm.IsChanged = true;
                    window.ActiveModsListView.ScrollIntoView(_vm.ActiveMods[selectedModIndex - 1]);
                }
            }
            else if (param is "down")
            {
                int selectedModIndex = window.ActiveModsListView.SelectedIndex;
                if (selectedModIndex != _vm.ActiveMods.Count - 1)
                {
                    _vm.ActiveMods.Move(selectedModIndex, selectedModIndex + 1);
                    _vm.IsChanged = true;
                    window.ActiveModsListView.ScrollIntoView(_vm.ActiveMods[selectedModIndex + 1]);
                }
            }
            else if (param is "presetUp")
            {
                int selectedModIndex = window.ModPresetListView.SelectedIndex;
                if (selectedModIndex is not 0)
                {
                    _vm.ActiveModPreset!.PresetMods.Move(selectedModIndex, selectedModIndex - 1);
                    _vm.IsPresetChanged = true;
                    window.ModPresetListView.ScrollIntoView(_vm.ActiveModPreset.PresetMods[selectedModIndex - 1]);
                }
            }
            else if (param is "presetDown")
            {
                int selectedModIndex = window.ModPresetListView.SelectedIndex;
                if (selectedModIndex != _vm.ActiveModPreset!.PresetMods.Count - 1)
                {
                    _vm.ActiveModPreset!.PresetMods.Move(selectedModIndex, selectedModIndex + 1);
                    _vm.IsPresetChanged = true;
                    window.ModPresetListView.ScrollIntoView(_vm.ActiveModPreset.PresetMods[selectedModIndex + 1]);
                }
            }
        }
    }
}