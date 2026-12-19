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
        public Playlist[]? Playlists;

        /// <summary>
        /// Mod ids.
        /// </summary>
        [JsonPropertyName("user_owned_subscription_ids")]
        public int[]? UserOwnedSubscriptionIds;
    }
}