using System.Text.Json;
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
        public string PlaylistName { get; set; }

        /// <summary>
        /// Playlist mods.
        /// </summary>
        [JsonPropertyName("mod_references")]
        public List<ActiveMod> Mods { get; set; } = [];

        /// <summary>
        /// Initializes a new instance of <see cref="Playlist"/>.
        /// </summary>
        public Playlist() { }

        /// <summary>
        /// Initializes a new instance of <see cref="Playlist"/>.
        /// </summary>
        /// <param name="playlistDescriptor">Playlist descriptor.</param>
        public Playlist(JsonElement playlistDescriptor)
        {
            PlaylistName = playlistDescriptor.GetProperty("name").GetString()!;
            int length = playlistDescriptor.GetProperty("mods_references").GetArrayLength();
            Mods = [with(length)];
            for (int i = 0; i < length; i++)
            {
                Mods[i] = new(playlistDescriptor.GetProperty("mods_references")[i]);
            }
        }

        /// <summary>
        /// Initializes a new instance of <see cref="Playlist"/>.
        /// </summary>
        /// <param name="preset">Instance of <see cref="ModPreset"/> to convert.</param>
        public Playlist(ModPreset preset)
        {
            PlaylistName = preset.PresetName;
            Mods = [with(preset.PresetMods.Count)];
            for (int i = 0; i < preset.PresetMods.Count; i++)
            {
                Mods.Add(new(preset.PresetMods[i]));
            }
        }
    }
}