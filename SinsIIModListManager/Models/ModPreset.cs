using CommunityToolkit.Mvvm.ComponentModel;
using SinsIIModListManager.Messages;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Represents a mod preset.
    /// </summary>
    public partial class ModPreset : ObservableObject
    {
        /// <summary>
        /// Preset name.
        /// </summary>
        public string PresetName { get; set; }

        /// <summary>
        /// Mods in the preset.
        /// </summary>
        public ObservableCollection<ModData> PresetMods { get; set; } = [];

        [ObservableProperty]
        [property: JsonIgnore]
        public partial ObservableCollection<ModData> PresetModsSearch { get; set; }

        /// <summary>
        /// Determines if a search is currently in progress in the preset mods.
        /// </summary>
        [JsonIgnore]
        public bool PresetModSearching { get; set; }

        /// <summary>
        /// Playlist associated with this preset.
        /// </summary>
        public string? AssociatedPlaylist { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <param name="associatedPlaylist">Associated playlist.</param>
        /// <param name="availableMods">List of available mods.</param>
        public ModPreset(Playlist associatedPlaylist, ReadOnlyCollection<ModData> availableMods)
        {
            PresetName = associatedPlaylist.PlaylistName!;
            AssociatedPlaylist = associatedPlaylist.PlaylistName;
            foreach (ActiveMod mod in associatedPlaylist.Mods!)
            {
                PresetMods.Add(availableMods.First(modData => modData.ModId == mod.Id));
            }
            PresetModsSearch = [with(PresetMods)];
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <param name="name">Preset name.</param>
        /// <param name="associatedPlaylist">Associated playlist.</param>
        public ModPreset(string name, Playlist? associatedPlaylist = null)
        {
            PresetModsSearch = [];
            PresetName = name;
            AssociatedPlaylist = associatedPlaylist?.PlaylistName;
            if (associatedPlaylist is not null)
            {
                GetModMessage message;
                foreach (ActiveMod mod in associatedPlaylist.Mods!)
                {
                    message = new(mod.Id);
                    ModData associatedMod = (ModData)Utils.CrossViewmodelMessenger.Send(message);
                    PresetMods.Add(new(mod, associatedMod.ModPath!, associatedMod.ModLogoUrl!));
                }
                PresetModsSearch = [with(PresetMods)];
            }
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <param name="originalPreset">Original preset.</param>
        /// <remarks>Constructor used for backups.</remarks>
        public ModPreset(ModPreset originalPreset)
        {
            PresetName = originalPreset.PresetName;
            PresetMods = [with(originalPreset.PresetMods)];
            PresetModsSearch = [with(PresetMods)];
            AssociatedPlaylist = originalPreset.AssociatedPlaylist;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <param name="presetDescriptor">Instance of <see cref="JsonElement"/> that describes the preset.</param>
        /// <remarks>Constructor used for importing presets from a file that describes multiple of them.</remarks>
        public ModPreset(JsonElement presetDescriptor)
        {
            PresetName = presetDescriptor.GetProperty("PresetName").GetString()!;
            foreach (JsonElement modDescriptor in presetDescriptor.GetProperty("PresetMods").EnumerateArray())
            {
                PresetMods.Add(new(modDescriptor, false));
            }
            PresetModsSearch = [with(PresetMods)];
            AssociatedPlaylist = presetDescriptor.GetProperty("AssociatedPlaylist").GetString();
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <remarks>Used for json deserialization.</remarks>
#pragma warning disable CS8618 // Il campo non nullable deve contenere un valore non Null all'uscita dal costruttore. Prendere in considerazione l'aggiunta del modificatore 'required' o la dichiarazione come nullable.
        public ModPreset()
#pragma warning restore CS8618 // Il campo non nullable deve contenere un valore non Null all'uscita dal costruttore. Prendere in considerazione l'aggiunta del modificatore 'required' o la dichiarazione come nullable.
        {
            PresetModsSearch = [];
        }

        /// <summary>
        /// Merges multiple presets in the current one.
        /// </summary>
        /// <param name="presets">List of presets to merge.</param>
        public void MergePresets(List<ModPreset> presets)
        {
            foreach (ModPreset preset in presets)
            {
                foreach (ModData mod in preset.PresetMods)
                {
                    if (!PresetMods.Contains(mod))
                    {
                        PresetMods.Add(mod);
                    }
                }
            }
            PresetModsSearch = [with(PresetMods)];
        }

        public override bool Equals(object? obj)
        {
            return obj is ModPreset data &&
                   PresetName == data.PresetName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(PresetName);
        }
    }
}