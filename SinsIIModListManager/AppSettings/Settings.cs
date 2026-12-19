namespace SinsIIModListManager.AppSettings
{
    /// <summary>
    /// Application settings.
    /// </summary>
    public static class Settings
    {
        /// <summary>
        /// Save events.
        /// </summary>
        [Flags]
        public enum SaveEvents
        {
            Disabled = 0,
            MoveMod = 1,
            AddMod = 2,
            RemoveMod = 4
        }

        /// <summary>
        /// Mod.io API settings.
        /// </summary>
        public static ModIoSettings ModIoSettings { get; set; } = new();

        /// <summary>
        /// Save settings for active mods list.
        /// </summary>
        public static ActiveModsSaveSettings ActiveModsSaveSettings { get; set; } = new();

        /// <summary>
        /// Save settings for preset mods list.
        /// </summary>
        public static PresetModsSaveSettings PresetModsSaveSettings { get; set;} = new();

        /// <summary>
        /// Playlist settings.
        /// </summary>
        public static PlaylistsSettings PlaylistsSettings { get; set; } = new();
    }
}