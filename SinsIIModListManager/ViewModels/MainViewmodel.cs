using SinsIIModListManager.Commands;
using SinsIIModListManager.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Main window viewmodel.
    /// </summary>
    public class MainViewmodel : INotifyPropertyChanged
    {
        /// <summary>
        /// Available mods.
        /// </summary>
        public ObservableCollection<ModData> AvailableMods { get; } = [];

        private ObservableCollection<ModData> _activeMods = [];

        /// <summary>
        /// Active mods.
        /// </summary>
        public ObservableCollection<ModData> ActiveMods
        {
            get => _activeMods;
            set
            {
                if (value != _activeMods)
                {
                    _activeMods = value;
                    PropertyChanged?.Invoke(this, new(nameof(ActiveMods)));
                }
            }
        }

        /// <summary>
        /// Mod presets.
        /// </summary>
        public ObservableCollection<ModPreset> Presets { get; } = [];

        private ModPreset? _activeModPreset;

        /// <summary>
        /// Selected mod preset.
        /// </summary>
        public ModPreset? ActiveModPreset
        {
            get => _activeModPreset;
            set
            {
                if (_activeModPreset != value)
                {
                    _activeModPreset = value;
                    PropertyChanged?.Invoke(this, new(nameof(ActiveModPreset)));
                }
            }
        }

        private bool _isPresetChanged;

        /// <summary>
        /// Indicates if changes have been made to a preset.
        /// </summary>
        public bool IsPresetChanged
        {
            get => _isPresetChanged;
            set
            {
                if (_isPresetChanged != value)
                {
                    _isPresetChanged = value;
                    PropertyChanged?.Invoke(this, new(nameof(IsPresetChanged)));
                }
            }
        }

        private bool _isChanged;

        /// <summary>
        /// Indicates if changes have been made.
        /// </summary>
        public bool IsChanged
        {
            get => _isChanged;
            set
            {
                if (_isChanged != value)
                {
                    _isChanged = value;
                    PropertyChanged?.Invoke(this, new(nameof(IsChanged)));
                }
            }
        }

        /// <summary>
        /// Command to move a mod up or down the list.
        /// </summary>
        public MoveModCommand MoveModCommand { get; }

        /// <summary>
        /// Command to add or remove a mod from the active mods list.
        /// </summary>
        public AddRemoveModCommand AddRemoveModCommand { get; }

        /// <summary>
        /// Command to save changes to mod configuration.
        /// </summary>
        public SaveChangesCommand SaveChangesCommand { get; }

        /// <summary>
        /// Command to add a new preset.
        /// </summary>
        public NewPresetCommand NewPresetCommand { get; }

        /// <summary>
        /// Command to remove a preset.
        /// </summary>
        public RemovePresetCommand RemovePresetCommand { get; }

        /// <summary>
        /// Command to apply a preset to the currently active mods.
        /// </summary>
        public LoadPresetCommand LoadPresetCommand { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="MainViewmodel"/>.
        /// </summary>
        public MainViewmodel()
        {
            string sins2AppDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sins2");
            string modsPath = Path.Combine(sins2AppDataPath, "mods\\modio\\5762");
            using FileStream stateJsonStream = new(Path.Combine(modsPath, "metadata\\state.json"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            JsonDocument stateJson = JsonDocument.Parse(stateJsonStream);
            ModData modData;
            foreach (JsonElement mod in stateJson.RootElement.GetProperty("Mods").EnumerateArray())
            {
                modData = new(mod);
                AvailableMods.Add(modData);
            }
            using FileStream enabledModsStream = new(Path.Combine(sins2AppDataPath, "settings\\.enabled_mods"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            JsonDocument enabledModsJson = JsonDocument.Parse(enabledModsStream);
            foreach (JsonElement mod in enabledModsJson.RootElement.GetProperty("enabled_mods").EnumerateArray())
            {
                ActiveMods.Add(AvailableMods.First(modData => modData.ModId == mod.GetProperty("id").GetInt32()));
            }
            string presetFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preset");
            if (Directory.Exists(presetFolderPath))
            {
                using FileStream presetJsonStream = new(Path.Combine(presetFolderPath, "presets.json"), FileMode.Open, FileAccess.Read, FileShare.None);
                Presets = JsonSerializer.Deserialize<ObservableCollection<ModPreset>>(presetJsonStream)!;
            }
            MoveModCommand = new(this);
            AddRemoveModCommand = new(this);
            SaveChangesCommand = new(this);
            NewPresetCommand = new(this);
            RemovePresetCommand = new(this);
            LoadPresetCommand = new(this);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}