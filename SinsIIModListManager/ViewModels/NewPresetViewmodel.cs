using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SinsIIModListManager.Messages;
using SinsIIModListManager.Models;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Viewmodel for new preset window.
    /// </summary>
    [ObservableObject]
    public partial class NewPresetViewmodel : ViewmodelBase
    {
        /// <summary>
        /// New preset.
        /// </summary>
        internal ModPreset? NewPreset { get; set; }

        /// <summary>
        /// New preset name.
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(NewPresetConfirmCommand))]
        public partial string? NewPresetName { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="NewPresetViewmodel"/>.
        /// </summary>
        public NewPresetViewmodel() : base()
        {
        }

        /// <summary>
        /// Confirms the creation of a new preset.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanConfirmCreation))]
        private void NewPresetConfirm()
        {
            NewPreset = new(NewPresetName!);
            CloseWindowMessage message = new(true);
            _ = Messenger.Send(message);
        }

        /// <summary>
        /// Determines if creation of a new preset can start.
        /// </summary>
        /// <returns><see langword="true"/> if creation can start, <see langword="false"/> otherwise.</returns>
        private bool CanConfirmCreation() => !string.IsNullOrWhiteSpace(NewPresetName);
    }
}