using SinsIIModListManager.Models;
using SinsIIModListManager.ViewModels;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace SinsIIModListManager.Commands
{
    /// <summary>
    /// Command to save changes to mod configuration.
    /// </summary>
    public class SaveChangesCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Main viewmodel.
        /// </summary>
        private readonly MainViewmodel _vm;

        /// <summary>
        /// Initializes a new instance of <see cref="SaveChangesCommand"/>.
        /// </summary>
        /// <param name="vm">Main viewmodel.</param>
        public SaveChangesCommand(MainViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            string param = (string)parameter!;
            if (param is "activeMods")
            {
                if (_vm.IsChanged)
                {
                    string enabledModsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sins2\\settings");
                    FileStream originalEnabledModsFile = new(Path.Combine(enabledModsFilePath, ".enabled_mods"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    FileStream backupEnabledModsFile = new(Path.Combine(enabledModsFilePath, ".enabled_mods.old"), FileMode.Create, FileAccess.Write, FileShare.None);
                    originalEnabledModsFile.CopyTo(backupEnabledModsFile);
                    backupEnabledModsFile.Dispose();
                    originalEnabledModsFile.Dispose();
                    List<ActiveMod> activeMods = [];
                    foreach (ModData mod in _vm.ActiveMods)
                    {
                        activeMods.Add(new ActiveMod(mod.ModId, mod.ModName!));
                    }
                    ActiveModsMetadata metadata = new(activeMods);
                    using FileStream jsonFileStream = new(Path.Combine(enabledModsFilePath, ".enabled_mods"), FileMode.Create, FileAccess.Write, FileShare.None);
                    JsonSerializerOptions jsonSerializerOptions = new()
                    {
                        WriteIndented = true
                    };
                    JsonSerializer.Serialize(jsonFileStream, metadata);
                    MessageBox.Show(Resources.Resources.ActiveModsConfigurationSavedMessageBoxText, Resources.Resources.ActiveModsConfigurationSavedMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    _vm.IsChanged = false;
                }
            }
            else if (param is "preset")
            {
                if (_vm.IsPresetChanged)
                {
                    string presetFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preset");
                    if (!Directory.Exists(presetFolderPath))
                    {
                        _ = Directory.CreateDirectory(presetFolderPath);
                    }
                    using FileStream presetsFile = new(Path.Combine(presetFolderPath, "presets.json"), FileMode.Create, FileAccess.Write, FileShare.None); ;
                    JsonSerializerOptions jsonOptions = new()
                    {
                        WriteIndented = true
                    };
                    JsonSerializer.Serialize(presetsFile, _vm.Presets, jsonOptions);
                    MessageBox.Show(Resources.Resources.ActiveModsConfigurationSavedMessageBoxText, Resources.Resources.ActiveModsConfigurationSavedMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    _vm.IsPresetChanged = false;
                }
            }
        }
    }
}