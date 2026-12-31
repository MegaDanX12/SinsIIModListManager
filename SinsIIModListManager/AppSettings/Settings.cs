namespace SinsIIModListManager.AppSettings
{
    /// <summary>
    /// Application settings.
    /// </summary>
    public class Settings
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
        /// Game installation path;
        /// </summary>
        public string? GameInstallPath { get; set; }

        /// <summary>
        /// Mod.io API settings.
        /// </summary>
        public ModIoSettings ModIoSettings { get; set; } = new();

        /// <summary>
        /// Save settings for active mods list.
        /// </summary>
        public ActiveModsSaveSettings ActiveModsSaveSettings { get; set; } = new();

        /// <summary>
        /// Save settings for preset mods list.
        /// </summary>
        public PresetModsSaveSettings PresetModsSaveSettings { get; set;} = new();

        /// <summary>
        /// Playlist settings.
        /// </summary>
        public PlaylistsSettings PlaylistsSettings { get; set; } = new();
    }
}