using System.Collections.ObjectModel;

namespace SinsIIModListManager.Models
{
    /// <summary>
    /// Represents a mod preset.
    /// </summary>
    public class ModPreset
    {
        /// <summary>
        /// Preset name.
        /// </summary>
        public string PresetName { get; set; }

        /// <summary>
        /// Mods in the preset.
        /// </summary>
        public ObservableCollection<ModData> PresetMods { get; init; } = [];

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <param name="name">Preset name.</param>
        public ModPreset(string name)
        {
            PresetName = name;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModPreset"/>.
        /// </summary>
        /// <remarks>Used for json deserialization.</remarks>
#pragma warning disable CS8618 // Il campo non nullable deve contenere un valore non Null all'uscita dal costruttore. Prendere in considerazione l'aggiunta del modificatore 'required' o la dichiarazione come nullable.
        public ModPreset()
#pragma warning restore CS8618 // Il campo non nullable deve contenere un valore non Null all'uscita dal costruttore. Prendere in considerazione l'aggiunta del modificatore 'required' o la dichiarazione come nullable.
        {
        }
    }
}