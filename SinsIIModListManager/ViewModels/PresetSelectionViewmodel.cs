using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SinsIIModListManager.Messages;
using SinsIIModListManager.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Viewmodel for preset selection.
    /// </summary>
    public partial class PresetSelectionViewmodel : ViewmodelBase
    {
        /// <summary>
        /// Mod presets.
        /// </summary>
        public ReadOnlyCollection<ModPreset> Presets { get; }

        /// <summary>
        /// Selected mod presets.
        /// </summary>
        public ObservableCollection<ModPreset> SelectedPresets { get; } = [];

        /// <summary>
        /// Initializes a new instance of <see cref="PresetSelectionViewmodel"/>.
        /// </summary>
        public PresetSelectionViewmodel() : base()
        {
            GetReadonlyPresets message = new();
            Presets = Utils.CrossViewmodelMessenger.Send(message);
        }

        /// <summary>
        /// Selects a preset.
        /// </summary>
        /// <param name="preset">Preset.</param>
        [RelayCommand]
        private void SelectPreset(ModPreset preset)
        {
            SelectedPresets.Add(preset);
        }

        /// <summary>
        /// Unselectes a preset.
        /// </summary>
        /// <param name="preset">Preset.</param>
        [RelayCommand]
        private void UnselectPreset(ModPreset preset)
        {
            SelectedPresets.Remove(preset);
        }

        /// <summary>
        /// Confirms the selected presets.
        /// </summary>
        [RelayCommand]
        private void PresetSelectionConfirm()
        {
            GetViewmodelInstanceMessage mainVMInstanceMessage = new(typeof(MainViewmodel));
            MainViewmodel mainVm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(mainVMInstanceMessage);
            if (!mainVm.IsGameRunning)
            {
                CloseWindowMessage message = new(true);
                _ = Messenger.Send(message);
            }
            else 
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}