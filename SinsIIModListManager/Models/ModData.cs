using System.Text.Json;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Info on a mod.
    /// </summary>
    public class ModData
    {
        /// <summary>
        /// Gets the type.
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// Mod version.
        /// </summary>
        public string? Version { get; set; }

        /// <summary>
        /// Mod unique identifier.
        /// </summary>
        public int ModId { get; init; }

        /// <summary>
        /// Mod name.
        /// </summary>
        public string? ModName { get; init; }

        /// <summary>
        /// Mod path on disk.
        /// </summary>
        public string? ModPath { get; set; }

        /// <summary>
        /// Url of mod logo shown.
        /// </summary>
        public string? ModLogoUrl { get; init; }

        /// <summary>
        /// Initializes a new instance of <see cref="ModData"/>.
        /// </summary>
        /// <param name="modData">Instance of <see cref="JsonElement"/> that describes the mod.</param>
        /// <param name="fromGame">Whether the data of the mod comes from game files.</param>
        public ModData(JsonElement modData, bool fromGame = true)
        {
            Type = 1;
            if (fromGame)
            {
                JsonElement profileElement = modData.GetProperty("Profile");
                ModId = modData.GetProperty("ID").GetInt32();
                ModName = profileElement.GetProperty("name").GetString();
                ModPath = modData.GetProperty("PathOnDisk").GetString()?.Replace('/', '\\');
                ModLogoUrl = profileElement.GetProperty("logo").GetProperty("thumb_640x360").GetString();
                Version = profileElement.GetProperty("modfile").GetProperty("version").GetString();
            }
            else
            {
                ModId = modData.GetProperty("ModId").GetInt32();
                ModName = modData.GetProperty("ModName").GetString();
                ModPath = modData.GetProperty("ModPath").GetString()?.Replace('/', '\\');
                ModLogoUrl = modData.GetProperty("ModLogoUrl").GetString();
                Version = modData.GetProperty("Version").GetString();
            }
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModData"/>.
        /// </summary>
        /// <param name="mod"><see cref="ActiveMod"/> instance associated with the mod.</param>
        /// <param name="modPath">Path to the mod.</param>
        /// <param name="modLogoUrl">Url of mod logo.</param>
        public ModData(ActiveMod mod, string modPath, string modLogoUrl)
        {
            ModId = mod.Id;
            ModName = mod.DisplayName;
            ModPath = modPath;
            ModLogoUrl = modLogoUrl;
            Version = mod.DisplayVersion;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModData"/>.
        /// </summary>
        /// <remarks>Used for json deserialization.</remarks>
        public ModData()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is ModData data &&
                   ModId == data.ModId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ModId);
        }
    }
}