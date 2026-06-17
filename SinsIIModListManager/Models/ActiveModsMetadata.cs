using System.Text.Json.Serialization;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Metadata for active mods.
    /// </summary>
    public class ActiveModsMetadata
    {
        [JsonPropertyName("version")]
        public int Version { get; set; }

        [JsonPropertyName("enabled_mods")]
        public List<ActiveMod> EnabledMods { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="ActiveModsMetadata"/>.
        /// </summary>
        /// <param name="activeMods">List of active mods.</param>
        public ActiveModsMetadata(List<ActiveMod> activeMods)
        {
            Version = 0;
            EnabledMods = activeMods;
        }
    }
}
