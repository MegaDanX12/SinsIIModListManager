namespace SinsIIModListManager.AppSettings
{
    /// <summary>
    /// Save settings for active mods list.
    /// </summary>
    public class ActiveModsSaveSettings
    {
        /// <summary>
        /// Whether to save changes on closing.
        /// </summary>
        public bool SaveOnClosing { get; set; }

        /// <summary>
        /// Events upon which changes are saved automatically.
        /// </summary>
        public Settings.SaveEvents SaveOnEvents { get; set; } = Settings.SaveEvents.Disabled;

        /// <summary>
        /// Minutes after which changes are saved automatically.
        /// </summary>
        public int SaveAfterMinutes { get; set; } = 0;

        /// <summary>
        /// Initializes a new instance of <see cref="ActiveModsSaveSettings"/>.
        /// </summary>
        public ActiveModsSaveSettings() { }

        /// <summary>
        /// Initializes a new instance of <see cref="ActiveModsSaveSettings"/>.
        /// </summary>
        /// <param name="saveOnClosing">Whether to save changes on closing.</param>
        /// <param name="saveOnEvents">Events upon which changes are saved automatically.</param>
        /// <param name="saveAfterMinutes">Minutes after which changes are saved automatically.</param>
        public ActiveModsSaveSettings(bool saveOnClosing, Settings.SaveEvents saveOnEvents, byte saveAfterMinutes)
        {
            SaveOnClosing = saveOnClosing;
            SaveOnEvents = saveOnEvents;
            SaveAfterMinutes = saveAfterMinutes;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ActiveModsSaveSettings"/>.
        /// </summary>
        /// <param name="other">Other instance of <see cref="ActiveModsSaveSettings"/>.</param>
        public ActiveModsSaveSettings(ActiveModsSaveSettings other)
        {
            SaveOnClosing = other.SaveOnClosing;
            SaveOnEvents = other.SaveOnEvents;
            SaveAfterMinutes= other.SaveAfterMinutes;
        }
    }
}