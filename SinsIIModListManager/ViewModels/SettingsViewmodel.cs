using Serilog;
using SinsIIModListManager.AppSettings;
using SinsIIModListManager.Messages;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Viewmodel for settings window.
    /// </summary>
    public partial class SettingsViewmodel : ViewmodelBase
    {
        /// <summary>
        /// Mod.io API settings.
        /// </summary>
        public ModIoSettings ModIoSettings { get; set; }

        /// <summary>
        /// Save settings for active mods list.
        /// </summary>
        public ActiveModsSaveSettings ActiveModsSaveSettings { get; set; }

        /// <summary>
        /// Save settings for preset mods list.
        /// </summary>
        public PresetModsSaveSettings PresetModsSaveSettings { get; set; }

        /// <summary>
        /// Playlist settings.
        /// </summary>
        public PlaylistsSettings PlaylistsSettings { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="SettingsViewmodel"/>.
        /// </summary>
        public SettingsViewmodel(Settings settings)
        {
            ModIoSettings = new(settings.ModIoSettings);
            ActiveModsSaveSettings = new(settings.ActiveModsSaveSettings);
            PresetModsSaveSettings = new(settings.PresetModsSaveSettings);
            PlaylistsSettings = new(settings.PlaylistsSettings);
            Utils.CrossViewmodelMessenger.Register<SettingsViewmodel, GetViewmodelInstanceMessage>(this, (_, message) =>
            {
                if (message.ViewmodelType == typeof(SettingsViewmodel))
                {
                    message.Reply(GetInstance());
                }
            });
            Log.Debug($"Registered {nameof(SettingsViewmodel)} as recipient of message {nameof(GetViewmodelInstanceMessage)} on the messenger {nameof(Utils.CrossViewmodelMessenger)} in class {nameof(Utils)}");
        }

        /// <summary>
        /// Returns the current instance.
        /// </summary>
        /// <returns>Current instance of <see cref="SettingsViewmodel"/>.</returns>
        private SettingsViewmodel GetInstance()
        {
            return this;
        }

        /// <summary>
        /// Saves and applies the settings.
        /// </summary>
        [RelayCommand]
        private void ApplySettingsConfirm()
        {
            CloseWindowMessage message = new(true);
            _ = Messenger.Send(message);
        }
    }
}