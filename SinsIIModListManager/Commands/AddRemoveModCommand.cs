using SinsIIModListManager.Models;
using SinsIIModListManager.ViewModels;
using System.Collections;
using System.Windows;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to add or remove a mod.
    /// </summary>
    public class AddRemoveModCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Main viewmodel.
        /// </summary>
        private readonly MainViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="AddRemoveModCommand"/>.
        /// </summary>
        /// <param name="vm">Main viewmodel.</param>
        public AddRemoveModCommand(MainViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            MainWindow window = Application.Current.Windows.OfType<MainWindow>().Single();
            string action = (string)parameter!;
            if (action is "add")
            {
                List<string> alreadyPresentMods = [];
                foreach (ModData modData in window.AvailableModsListView.SelectedItems)
                {
                    if (!_vm.ActiveMods.Contains(modData))
                    {
                        _vm.ActiveMods.Add(modData);
                        window.ActiveModsListView.ScrollIntoView(modData);
                    }
                    else
                    {
                        alreadyPresentMods.Add(modData.ModName!);
                    }
                }
                if (alreadyPresentMods.Count > 0)
                {
                    string messageText = Resources.Resources.ModsAlreadyActiveMessageBoxText + Environment.NewLine + Environment.NewLine;
                    foreach (string name in alreadyPresentMods)
                    {
                        messageText += name + Environment.NewLine;
                    }
                    MessageBox.Show(messageText, Resources.Resources.ModsAlreadyActiveMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                if (alreadyPresentMods.Count != window.AvailableModsListView.SelectedItems.Count)
                {
                    _vm.IsChanged = true;
                }
            }
            else if (action is "remove")
            {
                List<ModData> selectedActiveMods = [];
                foreach (ModData mod in window.ActiveModsListView.SelectedItems)
                {
                    selectedActiveMods.Add(mod);
                }
                foreach (ModData modData in selectedActiveMods)
                {
                    _vm.ActiveMods.Remove(modData);
                }
                _vm.IsChanged = true;
            }
            else if (action is "presetAdd")
            {
                List<string> alreadyPresentMods = [];
                foreach (ModData modData in window.AvailableModsListView.SelectedItems)
                {
                    if (!_vm.ActiveModPreset!.PresetMods.Contains(modData))
                    {
                        _vm.ActiveModPreset!.PresetMods.Add(modData);
                        window.ModPresetListView.ScrollIntoView(modData);
                    }
                    else
                    {
                        alreadyPresentMods.Add(modData.ModName!);
                    }
                }
                if (alreadyPresentMods.Count > 0)
                {
                    string messageText = Resources.Resources.ModsAlreadyActiveMessageBoxText + Environment.NewLine + Environment.NewLine;
                    foreach (string name in alreadyPresentMods)
                    {
                        messageText += name + Environment.NewLine;
                    }
                    MessageBox.Show(messageText, Resources.Resources.ModsAlreadyActiveMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                if (alreadyPresentMods.Count != window.AvailableModsListView.SelectedItems.Count)
                {
                    _vm.IsPresetChanged = true;
                }
            }
            else if (action is "presetRemove")
            {
                List<ModData> selectedPresetMods = [];
                foreach (ModData mod in window.ModPresetListView.SelectedItems)
                {
                    selectedPresetMods.Add(mod);
                }
                foreach (ModData modData in selectedPresetMods)
                {
                    _vm.ActiveModPreset!.PresetMods.Remove(modData);
                }
                _vm.IsPresetChanged = true;
            }
        }
    }
}