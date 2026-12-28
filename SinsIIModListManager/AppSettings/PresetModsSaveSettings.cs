namespace SinsIIModListManager.AppSettings
{
    /// <summary>
    /// Save settings for preset mods list.
    /// </summary>
    public class PresetModsSaveSettings
    {
        /// <summary>
        /// Whether to save changes on closing.
        /// </summary>
        public bool SaveOnClosing { get; set; }

        /// <summary>
        /// Whether changes to the active mods list are saved on preset load.
        /// </summary>
        public bool SaveOnPresetLoad { get; set; }

        /// <summary>
        /// Events upon which changes are saved automatically.
        /// </summary>
        public Settings.SaveEvents SaveOnEvents { get; set; } = Settings.SaveEvents.Disabled;

        /// <summary>
        /// Minutes after which changes are saved automatically.
        /// </summary>
        public int SaveAfterMinutes { get; set; } = 0;

        /// <summary>
        /// Initializes a new instance of <see cref="PresetModsSaveSettings"/>.
        /// </summary>
        public PresetModsSaveSettings() { }

        /// <summary>
        /// Initializes a new instance of <see cref="PresetModsSaveSettings"/>.
        /// </summary>
        /// <param name="saveOnClosing">Whether to save changes on closing.</param>
        /// <param name="saveOnPresetLoad">Whether changes to the active mods list are saved on preset load.</param>
        /// <param name="saveOnEvents">Events upon which changes are saved automatically.</param>
        /// <param name="saveAfterMinutes">Minutes after which changes are saved automatically.</param>
        public PresetModsSaveSettings(bool saveOnClosing, bool saveOnPresetLoad, Settings.SaveEvents saveOnEvents, byte saveAfterMinutes)
        {
            SaveOnClosing = saveOnClosing;
            SaveOnPresetLoad = saveOnPresetLoad;
            SaveOnEvents = saveOnEvents;
            SaveAfterMinutes = saveAfterMinutes;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="PresetModsSaveSettings"/>.
        /// </summary>
        /// <param name="other">Other instance of <see cref="PresetModsSaveSettings"/>.</param>
        public PresetModsSaveSettings(PresetModsSaveSettings other)
        {
            SaveOnClosing = other.SaveOnClosing;
            SaveOnPresetLoad = other.SaveOnPresetLoad;
            SaveOnEvents = other.SaveOnEvents;
            SaveAfterMinutes = other.SaveAfterMinutes;
        }
    }
}