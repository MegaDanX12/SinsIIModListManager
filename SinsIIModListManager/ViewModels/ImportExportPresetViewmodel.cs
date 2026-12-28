using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Win32;
using SinsIIModListManager.Messages;
using SinsIIModListManager.Views;
using System.IO;
using System.Windows;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Viewmodel for preset import operation.
    /// </summary>
    [ObservableObject]
    public partial class ImportExportPresetViewmodel : ViewmodelBase
    {
        /// <summary>
        /// Current operation.
        /// </summary>
        private readonly string _operation;

        /// <summary>
        /// Preset name.
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ImportExportPresetConfirmCommand))]
        public partial string? PresetName { get; set; }

        /// <summary>
        /// Json file path.
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ImportExportPresetConfirmCommand))]
        public partial string? PresetJsonFilePath { get; set; }

        /// <summary>
        /// Determines whether the name of the preset is editable.
        /// </summary>
        public bool IsNameEditable { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="ImportExportPresetViewmodel"/>.
        /// </summary>
        public ImportExportPresetViewmodel(string operation) : base()
        {
            _operation = operation;
            IsNameEditable = operation is "export" or "export_active";
        }

        /// <summary>
        /// Allows the user to select the json file that describes a preset.
        /// </summary>
        [RelayCommand]
        private void BrowseJsonFile()
        {
            if (_operation is "import")
            {
                OpenFileDialog openFileDialog = new()
                {
                    CheckFileExists = true,
                    DefaultDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Filter = "JSON|*.json"
                };
                if (openFileDialog.ShowDialog() is true)
                {
                    PresetJsonFilePath = openFileDialog.FileName;
                    PresetName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                }
            }
            else
            {
                OpenFolderDialog openFolderDialog = new()
                {
                    DefaultDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Multiselect = false
                };
                if (openFolderDialog.ShowDialog() is true)
                {
                    PresetJsonFilePath = openFolderDialog.FolderName;
                }
            }
        }

        /// <summary>
        /// Confirms the start of the import or export operation.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanConfirmImportExport))]
        private void ImportExportPresetConfirm()
        {
            GetViewmodelInstanceMessage mainVMInstanceMessage = new(typeof(MainViewmodel));
            MainViewmodel mainVm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(mainVMInstanceMessage);
            if (!mainVm.IsGameRunning)
            {
                if (_operation is "import" && string.IsNullOrWhiteSpace(PresetName))
                {
                    PresetName = Path.GetFileNameWithoutExtension(PresetJsonFilePath);
                }
                CloseWindowMessage message = new(true);
                _ = Messenger.Send(message);
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Determines whether the import or export operation can be confirmed.
        /// </summary>
        /// <remarks>Import requires a preset JSON file path. Export and active export operations require
        /// both a preset name and a preset JSON file path.</remarks>
        /// <returns><see langword="true"/> when the operation has all required values; otherwise, <see langword="false"/>.</returns>
        private bool CanConfirmImportExport()
        {
            return _operation switch
            {
                "import" => !string.IsNullOrWhiteSpace(PresetJsonFilePath),
                "export" or "export_active" => !(string.IsNullOrWhiteSpace(PresetName) || string.IsNullOrWhiteSpace(PresetJsonFilePath)),
                _ => false
            };
        }
    }
}