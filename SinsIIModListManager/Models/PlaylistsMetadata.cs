using System.Text.Json.Serialization;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Metadata for playlists.
    /// </summary>
    public class PlaylistsMetadata
    {
        /// <summary>
        /// Playlists.
        /// </summary>
        [JsonPropertyName("playlists")]
        public Playlist[]? Playlists { get; set; }
    }
}