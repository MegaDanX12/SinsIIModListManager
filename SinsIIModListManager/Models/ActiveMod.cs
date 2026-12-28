using System.Text.Json;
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
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DisplayVersion { get; set; }

        /// <summary>
        /// Inizializes a new instance of <see cref="ActiveMod"/>.
        /// </summary>
        public ActiveMod() { }

        /// <summary>
        /// Inizializes a new instance of <see cref="ActiveMod"/>.
        /// </summary>
        /// <param name="id">Mod id.</param>
        /// <param name="displayName">Mod display name.</param>
        /// <param name="version">Mod version.</param>
        public ActiveMod(int id, string displayName, string? version)
        {
            Type = 1;
            Id = id;
            DisplayName = displayName;
            DisplayVersion = string.IsNullOrWhiteSpace(version) ? null : version;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ActiveMod"/>.
        /// </summary>
        /// <param name="descriptor">Mod descriptor.</param>
        public ActiveMod(JsonElement descriptor)
        {
            Type = descriptor.GetProperty("type").GetInt32();
            Id = descriptor.GetProperty("id").GetInt32();
            DisplayName = descriptor.GetProperty("display_name").GetString()!;
            string? version = descriptor.GetProperty("version").GetString();
            DisplayVersion = string.IsNullOrWhiteSpace(version) ? null : version;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ActiveMod"/>.
        /// </summary>
        /// <param name="modData">Instance of <see cref="ModData"/> to convert.</param>
        public ActiveMod(ModData modData)
        {
            Type = 1;
            Id = modData.ModId;
            DisplayName = modData.ModName!;
            DisplayVersion = string.IsNullOrWhiteSpace(modData.Version) ? null : modData.Version;
        }
    }
}