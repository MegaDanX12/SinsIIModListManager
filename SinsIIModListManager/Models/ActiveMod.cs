using System.Text.Json.Serialization;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Represents an active mod in the enabled mods json.
    /// </summary>
    public class ActiveMod
    {
        [JsonPropertyName("type")]
        public int Type { get; set; }

        /// <summary>
        /// Mod id.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Mod name.
        /// </summary>
        [JsonPropertyName("display_name")]
        public string DisplayName { get; set; }

        [JsonPropertyName("display_version")]
        public string DisplayVersion { get; set; }

        /// <summary>
        /// Inizializes a new instance of <see cref="ActiveMod"/>.
        /// </summary>
        /// <param name="id">Mod id.</param>
        /// <param name="displayName">Mod display name.</param>
        /// <param name="version">Mod version.</param>
        public ActiveMod(int id, string displayName, string version)
        {
            Type = 1;
            Id = id;
            DisplayName = displayName;
            DisplayVersion = version;
        }
    }
}