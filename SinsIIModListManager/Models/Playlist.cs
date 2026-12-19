using System.Text.Json.Serialization;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Playlist data.
    /// </summary>
    public class Playlist
    {
        /// <summary>
        /// Playlist name.
        /// </summary>
        [JsonPropertyName("name")]
        public string? PlaylistName { get; }

        /// <summary>
        /// Playlist mods.
        /// </summary>
        [JsonPropertyName("mod_references")]
        public ActiveMod[]? Mods { get; }
    }
}