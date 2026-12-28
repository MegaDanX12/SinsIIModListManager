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
        /// Whether changes to a preset should also be reflected in the associated playlist and viceversa.
        /// </summary>
        public bool SyncPlaylistsWithAssociatedPreset { get; set; } = true;

        /// <summary>
        /// Initializes a new instance of <see cref="PlaylistsSettings"/>.
        /// </summary>
        public PlaylistsSettings() { }

        /// <summary>
        /// Initializes a new instance of <see cref="PlaylistsSettings"/>.
        /// </summary>
        /// <param name="newPresetsAsPlaylists">Whether new preset should also generate a playlist.</param>
        /// <param name="loadPlaylistsAsPresets">Whether already saved playlists should be loaded as presets.</param>
        /// <param name="syncPlaylistsWithAssociatedPreset">Whether changes to a preset should also be reflected in the associated playlist.</param>
        public PlaylistsSettings(bool newPresetsAsPlaylists, bool loadPlaylistsAsPresets, bool syncPlaylistsWithAssociatedPreset)
        {
            NewPresetsAsPlaylists = newPresetsAsPlaylists;
            LoadPlaylistsAsPresets = loadPlaylistsAsPresets;
            SyncPlaylistsWithAssociatedPreset = syncPlaylistsWithAssociatedPreset;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="PlaylistsSettings"/>.
        /// </summary>
        /// <param name="other">Other instance of <see cref="PlaylistsSettings"/>.</param>
        public PlaylistsSettings(PlaylistsSettings other)
        {
            NewPresetsAsPlaylists = other.NewPresetsAsPlaylists;
            LoadPlaylistsAsPresets = other.LoadPlaylistsAsPresets;
            SyncPlaylistsWithAssociatedPreset = other.SyncPlaylistsWithAssociatedPreset;
        }
    }
}