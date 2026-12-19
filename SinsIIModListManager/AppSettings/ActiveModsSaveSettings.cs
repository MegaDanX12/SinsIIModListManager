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
        public byte SaveAfterMinutes { get; set; } = 0;
    }
}