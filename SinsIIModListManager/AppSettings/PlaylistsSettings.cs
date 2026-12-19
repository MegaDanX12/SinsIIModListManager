namespace SinsIIModListManager.AppSettings
{
    /// <summary>
    /// Playlists settings.
    /// </summary>
    public class PlaylistsSettings
    {
        /// <summary>
        /// Whether new preset should also generate a playlist.
        /// </summary>
        public bool NewPresetsAsPlaylists { get; set; }

        /// <summary>
        /// Whether already saved playlists should be loaded as presets.
        /// </summary>
        public bool LoadPlaylistsAsPresets { get; set; }

        /// <summary>
        /// Whether changes to a preset should also be reflected in the associated playlist.
        /// </summary>
        public bool SyncPlaylistsWithAssociatedPreset { get; set; }
    }
}