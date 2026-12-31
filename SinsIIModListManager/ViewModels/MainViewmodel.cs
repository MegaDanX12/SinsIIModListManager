using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Indieteur.SAMAPI;
using Microsoft.Extensions.Configuration;
using Microsoft.Management.Infrastructure;
using Microsoft.Win32;
using Serilog;
using SinsIIModListManager.AppSettings;
using SinsIIModListManager.MessageResults;
using SinsIIModListManager.Messages;
using SinsIIModListManager.Models;
using SinsIIModListManager.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Main window viewmodel.
    /// </summary>
    [ObservableObject]
    public sealed partial class MainViewmodel : ViewmodelBase, IDisposable
    {
        /// <summary>
        /// Available mods.
        /// </summary>
        public ReadOnlyCollection<ModData> AvailableMods { get; private set; } = [];

        /// <summary>
        /// Available mods (search).
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<ModData> AvailableModsSearch { get; set; } = [];

        /// <summary>
        /// Currently active mods.
        /// </summary>
        public ObservableCollection<ModData> ActiveMods { get; set; } = [];

        /// <summary>
        /// Currently active mods.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<ModData> ActiveModsSearch { get; set; } = [];

        /// <summary>
        /// Determines if a search is being executed in the active mods.
        /// </summary>
        public bool ActiveModsSearching { get; set; }

        /// <summary>
        /// Mod presets.
        /// </summary>
        public ObservableCollection<ModPreset> Presets { get; private set; } = [];

        /// <summary>
        /// Selected mod preset.
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CreatePlaylistFromActivePresetCommand))]
        public partial ModPreset? ActiveModPreset { get; set; }

        /// <summary>
        /// Unmodified mod preset.
        /// </summary>
        public ModPreset? ActiveModPresetBackup { get; set; }

        /// <summary>
        /// Indicates if changes have been made to a preset.
        /// </summary>
        [ObservableProperty]
        public partial bool IsPresetChanged { get; set; }

        /// <summary>
        /// Indicates if changes have been made.
        /// </summary>
        [ObservableProperty]
        public partial bool IsChanged { get; set; }

        /// <summary>
        /// Json serialization options.
        /// </summary>
        private readonly JsonSerializerOptions jsonOptions = new()
        {
            WriteIndented = true,
        };

        /// <summary>
        /// Path to mod files and data.
        /// </summary>
        private string? _modsPath;

        /// <summary>
        /// The path to the mod files.
        /// </summary>
        private string? _modFilesPath;

        /// <summary>
        /// Path of game settings file.
        /// </summary>
        private string? _settingsFilePath;

        /// <summary>
        /// The path to the available mods file.
        /// </summary>
        private string? _availableModsFilePath;

        /// <summary>
        /// The file path for enabled mods.
        /// </summary>
        private string? _enabledModsFilePath;

        /// <summary>
        /// Whether the application initialization steps have been successfully completed.
        /// </summary>
        public bool InitializationSuccess { get; }

        /// <summary>
        /// WMI session.
        /// </summary>
        private CimSession? _wmiSession;

        /// <summary>
        /// Game process watcher.
        /// </summary>
        private ProcessWatcher? _gameProcessWatcher;

        /// <summary>
        /// Whether the game is running.
        /// </summary>
        public bool IsGameRunning { get; set; }

        /// <summary>
        /// WMI subscription.
        /// </summary>
        private IDisposable? _wmiSubscription;

        /// <summary>
        /// App settings.
        /// </summary>
        private Settings _appSettings;

        /// <summary>
        /// Timer for automatic save operation for active mods list.
        /// </summary>
        private System.Timers.Timer? _activeModsSaveTimer;

        /// <summary>
        /// Timer for automatic save operation for preset mods list.
        /// </summary>
        private System.Timers.Timer? _presetModsSaveTimer;

        /// <summary>
        /// Game playlists.
        /// </summary>
        public ObservableCollection<Playlist> Playlists { get; private set; } = [];

        /// <summary>
        /// Indicates whether the preset is being updated.
        /// </summary>
        private bool _presetUpdate;

        /// <summary>
        /// Initializes a new instance of <see cref="MainViewmodel"/>.
        /// </summary>
        public MainViewmodel() : base()
        {
            IConfigurationRoot loggingConfiguration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            loggingConfiguration["Serilog:WriteTo:FileSink:args:path"] = loggingConfiguration["Serilog:WriteTo:FileSink:args:path"]!.Replace("{timestamp}", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(loggingConfiguration)
                .CreateLogger();
            Log.Information($"Sins II Mod List Manager v{Assembly.GetExecutingAssembly().GetName().Version!}");
            Log.Information("Initializing application...");
            ReadAppSettingsFile();
            Log.Information("Looking for game installation...");
            if (FindGame())
            {
                InitializationSuccess = Initialize();
                if (InitializationSuccess)
                {
                    if (_presetUpdate)
                    {
                        SaveChanges("presetAdd");
                        _presetUpdate = false;
                    }
                    Log.Debug("Application was successfully initialized");
                }
                else
                {
                    Log.Fatal("Initialization failed");
                }
            }
            else
            {
                Log.Warning("Game not found");
                if (MessageBox.Show(Resources.Resources.GameNotFoundWarningMessageBoxText, Resources.Resources.GameNotFoundWarningMessageBoxTitle, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                {
                    DirectoryInfo gameDirectory;
                    OpenFolderDialog openFolderDialog = new()
                    {
                        DefaultDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        Multiselect = false
                    };
                    if (openFolderDialog.ShowDialog() is true)
                    {
                        gameDirectory = new(openFolderDialog.FolderName);
                        Log.Debug($"User provided game directory: {gameDirectory.FullName}");
                        if (gameDirectory.EnumerateFiles("*.exe", SearchOption.TopDirectoryOnly).Any(file => file.Name is "sins2.exe"))
                        {
                            _appSettings!.GameInstallPath = gameDirectory.FullName;
                            SaveSettings();
                            Log.Debug("Game executable found, initializing application...");
                            InitializationSuccess = Initialize();
                            if (InitializationSuccess)
                            {
                                if (_presetUpdate)
                                {
                                    SaveChanges("presetAdd");
                                    _presetUpdate = false;
                                }
                                Log.Debug("Application was successfully initialized");
                            }
                            else
                            {
                                Log.Fatal("Initialization failed");
                            }
                        }
                        else
                        {
                            Log.Fatal("Executable could not be found in the provided game directory");
                            _ = MessageBox.Show(Resources.Resources.GameNotFoundErrorMessageBoxText, Resources.Resources.GameNotFoundWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                            InitializationSuccess = false;
                        }
                    }
                    else
                    {
                        Log.Fatal("Initialization cancelled by user");
                        InitializationSuccess = false;
                    }
                }
                else
                {
                    Log.Fatal("Initialization cancelled by user");
                    InitializationSuccess = false;
                }
            }
            Utils.CrossViewmodelMessenger.Register<MainViewmodel, GetReadonlyPresets>(this, (_, message)
                => message.Reply(Presets.AsReadOnly()));
            Log.Debug($"Registered {nameof(MainViewmodel)} as recipient of message {nameof(GetReadonlyPresets)} on the messenger {nameof(Utils.CrossViewmodelMessenger)} in class {nameof(Utils)}");
            Utils.CrossViewmodelMessenger.Register<MainViewmodel, GetViewmodelInstanceMessage>(this, (_, message) =>
            {
                if (message.ViewmodelType == typeof(MainViewmodel))
                {
                    message.Reply(GetInstance());
                }
            });
            Log.Debug($"Registered {nameof(MainViewmodel)} as recipient of message {nameof(GetViewmodelInstanceMessage)} on the messenger {nameof(Utils.CrossViewmodelMessenger)} in class {nameof(Utils)}");
            Utils.CrossViewmodelMessenger.Register<MainViewmodel, GetModMessage>(this, (_, message)
                => message.Reply(AvailableMods.FirstOrDefault(mod => mod.ModId == message.ModId)!));
            Log.Debug($"Registered {nameof(MainViewmodel)} as recipient of message {nameof(GetModMessage)} on the messenger {nameof(Utils.CrossViewmodelMessenger)} in class {nameof(Utils)}");
            if (InitializationSuccess)
            {
                Log.Debug("Detecting if game is running...");
                if (Process.GetProcessesByName("sins2").Length is not 0)
                {
                    Log.Warning("Game is running");
                    IsGameRunning = true;
                }
                else
                {
                    Log.Debug("Game is not running");
                }
                SubscribeToProcessEvents();
                if (_appSettings!.ActiveModsSaveSettings.SaveAfterMinutes > 0)
                {
                    _activeModsSaveTimer = new(TimeSpan.FromMinutes(_appSettings!.ActiveModsSaveSettings.SaveAfterMinutes))
                    {
                        AutoReset = false
                    };
                    _activeModsSaveTimer.Elapsed += ActiveModsSaveTimer_Elapsed;
                    Log.Debug("Active mods save timer ready");
                }
                if (_appSettings!.PresetModsSaveSettings.SaveAfterMinutes > 0)
                {
                    _presetModsSaveTimer = new(TimeSpan.FromMinutes(_appSettings!.PresetModsSaveSettings.SaveAfterMinutes))
                    {
                        AutoReset = false
                    };
                    _presetModsSaveTimer.Elapsed += PresetModsSaveTimer_Elapsed;
                    Log.Debug("Preset save timer ready");
                }
            }
        }

        private void ActiveModsSaveTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            SaveChanges("activeModsAutosave");
        }

        private void PresetModsSaveTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            SaveChanges("presetAutosave");
        }

        /// <summary>
        /// Read the app settings file.
        /// </summary>
        private void ReadAppSettingsFile()
        {
            Log.Information("Loading app settings...");
            string settingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
            if (File.Exists(settingsFilePath))
            {
                Log.Debug("App settings file found");
                using FileStream settingsJsonStream = new(settingsFilePath, FileMode.Open, FileAccess.Read, FileShare.None);
                Log.Debug("Settings file opened");
                _appSettings = JsonSerializer.Deserialize<Settings>(settingsJsonStream)!;
                Log.Information("Settings loaded");
            }
            else
            {
                _appSettings = new();
                Log.Information("Settings file not found, loaded default settings");
            }
        }

        /// <summary>
        /// Initializes the application.
        /// </summary>
        /// <returns><see langword="true"/> if the initialization completed successfully, <see langword="false"/> otherwise.</returns>
        private bool Initialize()
        {
            string sins2AppDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sins2");
            if (Directory.Exists(sins2AppDataPath))
            {
                Log.Debug($"Game app data directory found: {sins2AppDataPath}");
                Log.Information("Detecting mod folder path...");
                _settingsFilePath = Path.Combine(sins2AppDataPath, "settings\\settings.json");
                if (File.Exists(_settingsFilePath))
                {
                    Log.Debug($"Settings file found: {_settingsFilePath}");
                    try
                    {
                        ReadSettingsFile(sins2AppDataPath);
                        _modFilesPath = Path.Combine(_modsPath!, "mods");
                        Log.Debug($"Mod files path: {_modFilesPath}");
                        Log.Information("Mod folder found");
                        Log.Information("Retrieving available mods list...");
                        _availableModsFilePath = Path.Combine(_modsPath!, "metadata\\state.json");
                        if (File.Exists(_availableModsFilePath))
                        {
                            Log.Debug($"State file found: {_availableModsFilePath}");
                            try
                            {
                                ReadStateFile();
                                Log.Information("Retrieving enabled mods list...");
                                _enabledModsFilePath = Path.Combine(sins2AppDataPath, "settings\\.enabled_mods");
                                if (File.Exists(_enabledModsFilePath))
                                {
                                    Log.Debug($"Enabled mods file found: {_enabledModsFilePath}");
                                    try
                                    {
                                        ReadEnabledModsFile();
                                        Log.Information("Loading playlist...");
                                        string playlistsFilePath = Path.Combine(sins2AppDataPath, @"settings\mod_playlists.json");
                                        if (File.Exists(playlistsFilePath))
                                        {
                                            Log.Debug($"Playlists file found: {Path.GetDirectoryName(playlistsFilePath)}");
                                            try
                                            {
                                                Log.Debug("Parsing playlists file...");
                                                using FileStream playlistFileStream = new(playlistsFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                                                PlaylistsMetadata playlistsData = JsonSerializer.Deserialize<PlaylistsMetadata>(playlistFileStream)!;
                                                Playlists = [with(playlistsData.Playlists!)];
                                                Log.Debug($"Playlists found: [{string.Join(", ", Playlists.Select(playlist => playlist.PlaylistName))}]");
                                                Log.Information($"Playlists loaded, number of elements: {Playlists.Count}");
                                            }
                                            catch (Exception ex)
                                            {
                                                Log.Fatal("Failed to initialize application: could not read playlists data");
                                                Log.Fatal($"Exception stacktrace: {ex.StackTrace}");
                                                _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                                    + Resources.Resources.PlaylistsDataReadErrorMessage + ex.Message,
                                                    Resources.Resources.InitializationFailureErrorMessageTitle,
                                                    MessageBoxButton.OK, MessageBoxImage.Error);
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            Log.Warning("No playlists found");
                                        }
                                        Log.Information("Loading presets...");
                                        string presetFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preset");
                                        if (Directory.Exists(presetFolderPath) && File.Exists(presetFolderPath + "\\presets.json"))
                                        {
                                            try
                                            {
                                                Log.Debug($"Preset file found: {presetFolderPath}");
                                                Log.Debug("Parsing presets file...");
                                                using FileStream presetJsonStream = new(Path.Combine(presetFolderPath, "presets.json"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                                                Presets = JsonSerializer.Deserialize<ObservableCollection<ModPreset>>(presetJsonStream)!;
                                                Log.Debug($"Presets found: [{string.Join(", ", Presets.Select(preset => preset.PresetName))}]");
                                                Log.Information($"Presets loaded, number of elements: {Presets.Count}");
                                                List<Tuple<string, string>> associationsError = [];
                                                foreach (ModPreset preset in Presets)
                                                {
                                                    preset.PresetModsSearch = [with(preset.PresetMods)];
                                                    if (preset.AssociatedPlaylist is not null &&
                                                        !Playlists.Any(playlist => playlist.PlaylistName == preset.AssociatedPlaylist))
                                                    {
                                                        associationsError.Add(new(preset.PresetName, preset.AssociatedPlaylist));
                                                        preset.AssociatedPlaylist = null;
                                                    }
                                                }
                                                if (associationsError.Count > 0)
                                                {
                                                    _presetUpdate = true;
                                                    StringBuilder builder = new();
                                                    for (int i = 0; i < associationsError.Count; i++)
                                                    {
                                                        builder.Append($"{associationsError[i].Item1} => {associationsError[i].Item2}");
                                                        if (i < associationsError.Count - 1)
                                                        {
                                                            builder.Append(", ");
                                                        }
                                                    }
                                                    Log.Warning($"The following presets are associated with a playlist that no longer exists: {builder}");
                                                }
                                                if (_appSettings.PlaylistsSettings.LoadPlaylistsAsPresets)
                                                {
                                                    ModPreset? preset;
                                                    foreach (Playlist playlist in Playlists)
                                                    {
                                                        preset = Presets.FirstOrDefault(preset => !string.IsNullOrWhiteSpace(preset.AssociatedPlaylist) && preset.AssociatedPlaylist == playlist.PlaylistName);
                                                        if (preset is null)
                                                        {
                                                            preset = new(playlist, AvailableMods);
                                                            Presets.Add(preset);
                                                            _presetUpdate = true;
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Log.Fatal("Failed to initialize application: could not read presets data");
                                                Log.Fatal($"Exception stacktrace: {ex.StackTrace}");
                                                _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                                    + Resources.Resources.PresetDataReadFailureErrorMessage + ex.Message,
                                                    Resources.Resources.InitializationFailureErrorMessageTitle,
                                                    MessageBoxButton.OK, MessageBoxImage.Error);
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            Log.Warning("No presets found");
                                        }
                                        Log.Information("Initialization complete");
                                        return true;
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Fatal("Failed to initialize application: could not read active mods data");
                                        Log.Fatal($"Exception stacktrace: {ex.StackTrace}");
                                        _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.EnabledModsReadFailureErrorMessage + ex.Message,
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                                        return false;
                                    }
                                }
                                else
                                {
                                    Log.Fatal("Failed to initialize application: could not read active mods data, the file is missing");
                                    _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.EnabledModsReadFailureErrorMessage + "File missing",
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                                    return false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Fatal("Failed to initialize application: could not read available mods data");
                                Log.Fatal($"Exception stacktrace: {ex.StackTrace}");
                                _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.AvailableModsReadFailureErrorMessage + ex.Message,
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                                return false;
                            }
                        }
                        else
                        {
                            Log.Fatal("Failed to initialize application: could not read available mods data, the file is missing");
                            _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.AvailableModsReadFailureErrorMessage + "File missing",
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("Failed to initialize application: could not read settings file");
                        Log.Error($"Exception stacktrace: {ex.StackTrace}");
                        _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.SettingsReadFailureErrorMessage + ex.Message,
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
                else
                {
                    Log.Error("Failed to initialize application: could not read settings, the file is missing");
                    _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.SettingsReadFailureErrorMessage + "File missing",
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            else
            {
                Log.Error("Failed to initialize application: the game app data directory is missing");
                _ = MessageBox.Show(Resources.Resources.InitializationFailureErrorMessageText
                                            + Resources.Resources.GameAppDataDirectoryMissingErrorMessage,
                                            Resources.Resources.InitializationFailureErrorMessageTitle,
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Detects if the game is installed.
        /// </summary>
        /// <returns><see langword="true"/> is the game is found, otherwise <see langword="false"/>.</returns>
        private bool FindGame()
        {
            bool gameFound = false;
            if (string.IsNullOrWhiteSpace(_appSettings.GameInstallPath))
            {
                #region Epic Games Launcher (legacy)
                Log.Debug("Looking for Epic Games Launcher (legacy)...");
                RegistryKey? uninstallKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
                RegistryKey? applicationKey;
                string? gamePath = null;
                if (uninstallKey is not null)
                {
                    List<string> subkeysOpenFailure = [];
                    foreach (string subkey in uninstallKey.GetSubKeyNames())
                    {
                        applicationKey = uninstallKey.OpenSubKey(subkey);
                        if (applicationKey is not null)
                        {
                            string? displayName = (string?)applicationKey.GetValue("DisplayName");
                            applicationKey.Dispose();
                            if (!string.IsNullOrWhiteSpace(displayName) && displayName is "Epic Games Launcher")
                            {
                                Log.Debug("Launcher found");
                                Log.Debug("Reading installed apps manifests...");
                                DirectoryInfo manifestsDirectory = new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Epic\EpicGamesLauncher\Data\Manifests"));
                                if (manifestsDirectory.Exists)
                                {
                                    foreach (FileInfo file in manifestsDirectory.EnumerateFiles("*.item", SearchOption.TopDirectoryOnly))
                                    {
                                        using FileStream installInfoFileStream = new(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                                        using JsonDocument installInfoJson = JsonDocument.Parse(installInfoFileStream);
                                        if (installInfoJson.RootElement.TryGetProperty("DisplayName", out JsonElement value))
                                        {
                                            string? elementValue = value.GetString();
                                            if (!string.IsNullOrWhiteSpace(elementValue) && elementValue is "Sins of a Solar Empire 2")
                                            {
                                                gameFound = true;
                                                Log.Information("Game installation found on Epic Games Launcher");
                                                if (installInfoJson.RootElement.TryGetProperty("InstallLocation", out value))
                                                {
                                                    elementValue = value.GetString();
                                                    if (!string.IsNullOrWhiteSpace(elementValue))
                                                    {
                                                        gamePath = elementValue;
                                                        Log.Debug($"Game path: {gamePath}");
                                                        _appSettings.GameInstallPath = gamePath;
                                                    }
                                                }
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    Log.Error("Failed to find game: manifests directory missing");
                                }
                                break;
                            }
                        }
                        else
                        {
                            subkeysOpenFailure.Add(subkey);
                        }
                    }
                    uninstallKey.Dispose();
                }
                else
                {
                    Log.Error("Failed to list installed applications: could not open registry key");
                }
                #endregion
                #region Epic Games Launcher
                if (!gameFound)
                {
                    Log.Debug("Looking for Epic Games Launcher...");
                    uninstallKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall");
                    if (uninstallKey is not null)
                    {
                        List<string> subkeysOpenFailure = [];
                        foreach (string subkey in uninstallKey.GetSubKeyNames())
                        {
                            applicationKey = uninstallKey.OpenSubKey(subkey);
                            if (applicationKey is not null)
                            {
                                string? displayName = (string?)applicationKey.GetValue("DisplayName");
                                applicationKey.Dispose();
                                if (!string.IsNullOrWhiteSpace(displayName) && displayName is "Epic Games Launcher")
                                {
                                    Log.Debug("Launcher found");
                                    Log.Debug("Reading installations file...");
                                    string installationsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"com.epicgames.eglv2\installations.jsonl");
                                    if (File.Exists(installationsFilePath))
                                    {
                                        try
                                        {
                                            using StreamReader reader = new(installationsFilePath, Encoding.UTF8);
                                            using JsonDocument metadata = JsonDocument.Parse(reader.ReadLine()!);
                                            JsonDocument entry;
                                            for (byte i = 0; i < metadata.RootElement.GetProperty("entries").GetByte(); i++)
                                            {
                                                entry = JsonDocument.Parse(reader.ReadLine()!);
                                                if (entry.RootElement.GetProperty("complete").GetBoolean() &&
                                                    entry.RootElement.GetProperty("launchExecutable").GetString() is "sins2.exe")
                                                {
                                                    gameFound = true;
                                                    Log.Information("Game installation found on Epic Games Launcher");
                                                    gamePath = entry.RootElement.GetProperty("dir").GetString();
                                                    Log.Debug($"Game path: {gamePath}");
                                                    _appSettings.GameInstallPath = gamePath;
                                                    break;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error($"Failed to read installations file: {ex.Message}");
                                            if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                                            {
                                                Log.Error(ex.StackTrace);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Log.Error("Unable to find game: installations file missing");
                                    }
                                    break;
                                }
                            }
                            else
                            {
                                subkeysOpenFailure.Add(subkey);
                            }
                        }
                        uninstallKey.Dispose();
                    }
                    else
                    {
                        Log.Error("Failed to list installed applications: could not open registry key");
                    }
                }
                #endregion
                #region Steam
                if (!gameFound)
                {
                    Log.Debug("Looking for Steam Launcher...");
                    RegistryKey? steamKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Steam");
                    if (steamKey is not null)
                    {
                        Log.Debug("Steam Launcher found");
                        SteamAppsManager manager = new(Path.GetDirectoryName((string)steamKey.GetValue("UninstallString")!));
                        SteamApp sins2App = manager.SteamApps.FindAppByName("Sins of a Solar Empire 2");
                        if (sins2App is not null)
                        {
                            gameFound = true;
                            Log.Debug("Game installation found on Steam Launcher");
                            gamePath = sins2App.InstallDir;
                            Log.Debug($"Game path: {gamePath}");
                            _appSettings.GameInstallPath = gamePath;
                        }
                    }
                    else
                    {
                        Log.Warning("Steam Launcher not found");
                    }
                }
                #endregion
                SaveSettings();
            }
            else
            {
                DirectoryInfo gameDirectory = new(_appSettings.GameInstallPath);
                return gameDirectory.EnumerateFiles().SingleOrDefault(file => file.Name is "sins2.exe") is not null;
            }
            return gameFound;
        }
        #region Read configuration methods
        /// <summary>
        /// Reads the game settings file to retrieve the mods path.
        /// </summary>
        /// <param name="sins2AppDataPath">Path to app data folder.</param>
        private void ReadSettingsFile(string sins2AppDataPath)
        {
            Log.Debug("Parsing settings file...");
            using FileStream settingsJsonStream = new(_settingsFilePath!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using JsonDocument settingsJson = JsonDocument.Parse(settingsJsonStream);
            Log.Debug("Retrieving mods path...");
            if (settingsJson.RootElement.TryGetProperty("modding.custom_mod_folder_path", out JsonElement property))
            {
                string baseModPath = Regex.Unescape(property.GetString()!)!;
                Log.Debug($"Base mod path found: {baseModPath}");
                _modsPath = Path.Combine(baseModPath, "modio\\5762");
                Log.Debug($"Full mods path: {_modsPath}");
            }
            else
            {
                _modsPath = Path.Combine(sins2AppDataPath, "mods\\modio\\5762");
                Log.Debug($"Setting not found, using default path: {_modsPath}");
            }
        }

        /// <summary>
        /// Reads the state file to retrieve the available mods.
        /// </summary>
        private void ReadStateFile()
        {
            Log.Debug("Parsing state file...");
            using FileStream stateJsonStream = new(_availableModsFilePath!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using JsonDocument stateJson = JsonDocument.Parse(stateJsonStream);
            ModData modData;
            List<ModData> mods = [];
            foreach (JsonElement mod in stateJson.RootElement.GetProperty("Mods").EnumerateArray())
            {
                modData = new(mod);
                mods.Add(modData);
                AvailableModsSearch.Add(modData);
            }
            AvailableMods = mods.AsReadOnly();
            Log.Debug($"Currently available mods: [{string.Join(", ", AvailableMods.Select(mod => mod.ModName))}]");
            Log.Information($"Available mods list retrieved, number of elements: {AvailableMods.Count}");
        }

        /// <summary>
        /// Reads the enabled mods file.
        /// </summary>
        private void ReadEnabledModsFile()
        {
            ModData modData;
            Log.Debug("Parsing enabled mods file...");
            using FileStream enabledModsStream = new(_enabledModsFilePath!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using JsonDocument enabledModsJson = JsonDocument.Parse(enabledModsStream);
            foreach (JsonElement mod in enabledModsJson.RootElement.GetProperty("enabled_mods").EnumerateArray())
            {
                modData = AvailableMods.First(modData => modData.ModId == mod.GetProperty("id").GetInt32());
                ActiveMods.Add(modData);
                ActiveModsSearch.Add(modData);
            }
            Log.Debug($"Currently active mods: [{string.Join(", ", ActiveMods.Select(mod => mod.ModName))}]");
            Log.Information($"Enabled mods list retrieved, number of elements: {ActiveMods.Count}");
        }
        #endregion

        /// <summary>
        /// Subscribes to game process start and stop events.
        /// </summary>
        /// <param name="reinitialize">Whether the WMI session needs to be reinitialized.</param>
        public void SubscribeToProcessEvents(bool reinitialize = false)
        {
            if (!DesignerProperties.GetIsInDesignMode(new()))
            {
                if (reinitialize)
                {
                    _wmiSubscription!.Dispose();
                    _wmiSession!.Close();
                }
                _wmiSession = CimSession.Create(null);
                Log.Debug("WMI session opened");
                if (!reinitialize)
                {
                    _gameProcessWatcher = new();
                }
                _wmiSubscription = _wmiSession.SubscribeAsync(@"root\cimv2", "WQL", "SELECT targetInstance.Name FROM __InstanceCreationEvent WITHIN 3 WHERE targetinstance isa \"Win32_Process\" AND targetinstance.ExecutablePath LIKE \"%sins2.exe\"").Subscribe(_gameProcessWatcher);
                _wmiSubscription = _wmiSession.SubscribeAsync(@"root\cimv2", "WQL", "SELECT targetInstance.Name FROM __InstanceDeletionEvent WITHIN 3 WHERE targetinstance isa \"Win32_Process\" AND targetinstance.ExecutablePath LIKE \"%sins2.exe\"").Subscribe(_gameProcessWatcher);
                Log.Debug("Game process events subscriptions active");
            }
        }

        /// <summary>
        /// Returns the current instance of this class.
        /// </summary>
        /// <returns>Current instance of <see cref="MainViewmodel"/>.</returns>
        private MainViewmodel GetInstance()
        {
            return this;
        }
        #region Mod move\add\remove methods
        /// <summary>
        /// Moves a mod up or down the list.
        /// </summary>
        /// <param name="target">Direction of movement.</param>
        [RelayCommand]
        private void MoveMod(string? target)
        {
            if (!IsGameRunning)
            {
                Log.Information("Moving mod...");
                CurrentSelectionMessage message;
                ListScrollActionMessage scrollMessage;
                Log.Debug("Retrieving currently selected mod index...");
                if (target is "up")
                {
                    message = new(Utils.Source.Active, Utils.SelectionDataType.Index);
                    int selectedModIndex = ((CurrentSelectionResult)Messenger.Send(message)).CurrentSelectionIndex;
                    Log.Debug($"Currently selected mod index: {selectedModIndex}");
                    string modName = ActiveMods[selectedModIndex].ModName!;
                    if (selectedModIndex is not 0)
                    {
                        ActiveMods.Move(selectedModIndex, selectedModIndex - 1);
                        ActiveModsSearch.Move(selectedModIndex, selectedModIndex - 1);
                        Log.Debug($"Mod {modName} moved to index {selectedModIndex - 1}");
                        IsChanged = true;
                        Log.Debug("Sending scroll message...");
                        scrollMessage = new(Utils.MoveTarget.Up, ActiveMods[selectedModIndex - 1]);
                        Messenger.Send(scrollMessage);
                        Log.Information("Mod moved one spot up");
                        if (_appSettings!.ActiveModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.MoveMod))
                        {
                            SaveChanges("activeModsSaveOnEvent");
                        }
                        else
                        {
                            _activeModsSaveTimer?.Start();
                        }
                    }
                }
                else if (target is "down")
                {
                    message = new(Utils.Source.Active, Utils.SelectionDataType.Index);
                    int selectedModIndex = ((CurrentSelectionResult)Messenger.Send(message)).CurrentSelectionIndex;
                    Log.Debug($"Currently selected mod index: {selectedModIndex}");
                    string modName = ActiveMods[selectedModIndex].ModName!;
                    if (selectedModIndex != ActiveMods.Count - 1)
                    {
                        ActiveMods.Move(selectedModIndex, selectedModIndex + 1);
                        ActiveModsSearch.Move(selectedModIndex, selectedModIndex + 1);
                        Log.Debug($"Mod {modName} moved to index {selectedModIndex - 1}");
                        IsChanged = true;
                        Log.Debug("Sending scroll message...");
                        scrollMessage = new(Utils.MoveTarget.Down, ActiveMods[selectedModIndex + 1]);
                        Messenger.Send(scrollMessage);
                        Log.Information("Mod moved one spot down");
                        if (_appSettings!.ActiveModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.MoveMod))
                        {
                            SaveChanges("activeModsSaveOnEvent");
                        }
                        else
                        {
                            _activeModsSaveTimer?.Start();
                        }
                    }
                }
                else if (target is "presetUp")
                {
                    message = new(Utils.Source.Preset, Utils.SelectionDataType.Index);
                    int selectedModIndex = ((CurrentSelectionResult)Messenger.Send(message)).CurrentSelectionIndex;
                    Log.Debug($"Currently selected mod index: {selectedModIndex}");
                    string modName = ActiveMods[selectedModIndex].ModName!;
                    if (selectedModIndex is not 0)
                    {
                        ActiveModPreset!.PresetMods.Move(selectedModIndex, selectedModIndex - 1);
                        ActiveModPreset!.PresetModsSearch.Move(selectedModIndex, selectedModIndex - 1);
                        Log.Debug($"Mod {modName} moved to index {selectedModIndex - 1}");
                        if (_appSettings.PlaylistsSettings.SyncPlaylistsWithAssociatedPreset && !string.IsNullOrWhiteSpace(ActiveModPreset!.AssociatedPlaylist))
                        {
                            Playlist? associatedPlaylist = Playlists.FirstOrDefault(playlist => playlist.PlaylistName == ActiveModPreset!.AssociatedPlaylist);
                            if (associatedPlaylist is not null)
                            {
                                associatedPlaylist.Mods.MoveUp(selectedModIndex);
                                SaveChanges("playlist");
                            }
                        }
                        IsPresetChanged = true;
                        Log.Debug("Sending scroll message...");
                        scrollMessage = new(Utils.MoveTarget.Preset, ActiveModPreset.PresetMods[selectedModIndex - 1]);
                        Messenger.Send(scrollMessage);
                        Log.Information("Mod moved one spot up");
                        if (_appSettings!.PresetModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.MoveMod))
                        {
                            SaveChanges("presetSaveOnEvent");
                        }
                        else
                        {
                            _presetModsSaveTimer?.Start();
                        }
                    }
                }
                else if (target is "presetDown")
                {
                    message = new(Utils.Source.Preset, Utils.SelectionDataType.Index);
                    int selectedModIndex = ((CurrentSelectionResult)Messenger.Send(message)).CurrentSelectionIndex;
                    Log.Debug($"Currently selected mod index: {selectedModIndex}");
                    string modName = ActiveMods[selectedModIndex].ModName!;
                    if (selectedModIndex != ActiveModPreset!.PresetMods.Count - 1)
                    {
                        ActiveModPreset!.PresetMods.Move(selectedModIndex, selectedModIndex + 1);
                        ActiveModPreset!.PresetModsSearch.Move(selectedModIndex, selectedModIndex + 1);
                        Log.Debug($"Mod {modName} moved to index {selectedModIndex - 1}");
                        if (_appSettings.PlaylistsSettings.SyncPlaylistsWithAssociatedPreset && !string.IsNullOrWhiteSpace(ActiveModPreset!.AssociatedPlaylist))
                        {
                            Playlist? associatedPlaylist = Playlists.FirstOrDefault(playlist => playlist.PlaylistName == ActiveModPreset!.AssociatedPlaylist);
                            if (associatedPlaylist is not null)
                            {
                                associatedPlaylist.Mods.MoveDown(selectedModIndex);
                                SaveChanges("playlist");
                            }
                        }
                        IsPresetChanged = true;
                        Log.Debug("Sending scroll message...");
                        scrollMessage = new(Utils.MoveTarget.Preset, ActiveModPreset.PresetMods[selectedModIndex + 1]);
                        Messenger.Send(scrollMessage);
                        Log.Information("Mod movedone spot down");
                        if (_appSettings!.PresetModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.MoveMod))
                        {
                            SaveChanges("presetSaveOnEvent");
                        }
                        else
                        {
                            _presetModsSaveTimer?.Start();
                        }
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Adds a mod.
        /// </summary>
        /// <remarks>Handler for double click event on the available mods list.</remarks>
        [RelayCommand]
        private void AddModGeneric()
        {
            GetActiveTabMessage message = new();
            int selectedTabIndex = (int)Messenger.Send(message);
            if (selectedTabIndex is 0)
            {
                AddMod("add");
            }
            else
            {
                AddMod("presetAdd");
            }
        }

        /// <summary>
        /// Adds a mod.
        /// </summary>
        /// <param name="action">Where to add the mod.</param>
        [RelayCommand]
        private void AddMod(string? action)
        {
            if (!IsGameRunning)
            {
                Log.Information("Adding mods...");
                ResetSearchMessage resetSearchMessage;
                ListScrollActionMessage scrollActionMessage;
                Log.Debug("Retrieving currently selected items...");
                CurrentSelectionMessage selectionMessage = new(Utils.Source.Available, Utils.SelectionDataType.ItemsList);
                List<ModData> selectedItems = ((CurrentSelectionResult)Messenger.Send(selectionMessage)).CurrentSelection!;
                Log.Debug($"Currently selected items: [{string.Join(", ", selectedItems.Select(mod => mod.ModName))}]");
                if (action is "add")
                {
                    Log.Debug("Resetting active mods search...");
                    resetSearchMessage = new(Utils.Source.Active);
                    Messenger.Send(resetSearchMessage);
                    Search("_active");
                }
                else
                {
                    if (ActiveModPreset is not null)
                    {
                        Log.Debug("Resetting preset mods search...");
                        resetSearchMessage = new(Utils.Source.Preset);
                        Messenger.Send(resetSearchMessage);
                        Search("_preset");
                    }
                }
                if (action is "add")
                {
                    List<string> alreadyPresentMods = [];
                    Log.Information("Adding mods to active mod list...");
                    foreach (ModData modData in selectedItems)
                    {
                        if (!ActiveMods.Contains(modData))
                        {
                            ActiveMods.Add(modData);
                            ActiveModsSearch.Add(modData);
                            Log.Debug($"Added mod {modData.ModName}");
                        }
                        else
                        {
                            alreadyPresentMods.Add(modData.ModName!);
                        }
                    }
                    scrollActionMessage = new(Utils.MoveTarget.Active, selectedItems[^1]);
                    Messenger.Send(scrollActionMessage);
                    if (alreadyPresentMods.Count > 0)
                    {
                        Log.Debug($"Mods already present: [{string.Join(", ", alreadyPresentMods)}]");
                        string messageText = Resources.Resources.ModsAlreadyActiveMessageBoxText + Environment.NewLine + Environment.NewLine;
                        foreach (string name in alreadyPresentMods)
                        {
                            messageText += name + Environment.NewLine;
                        }
                        MessageBox.Show(messageText, Resources.Resources.ModsAlreadyActiveMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                    if (alreadyPresentMods.Count != selectedItems.Count)
                    {
                        IsChanged = true;
                    }
                    Log.Information("Mods added");
                    if (_appSettings!.ActiveModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.AddMod))
                    {
                        SaveChanges("activeModsSaveOnEvent");
                    }
                    else
                    {
                        _activeModsSaveTimer?.Start();
                    }
                }
                else if (action is "presetAdd")
                {
                    if (ActiveModPreset is not null)
                    {
                        Log.Information("Adding mods to preset mod list...");
                        List<string> alreadyPresentMods = [];
                        foreach (ModData modData in selectedItems)
                        {
                            if (!ActiveModPreset!.PresetMods.Contains(modData))
                            {
                                ActiveModPreset!.PresetMods.Add(modData);
                                ActiveModPreset!.PresetModsSearch.Add(modData);
                                if (_appSettings.PlaylistsSettings.SyncPlaylistsWithAssociatedPreset && !string.IsNullOrWhiteSpace(ActiveModPreset!.AssociatedPlaylist))
                                {
                                    Playlist? associatedPlaylist = Playlists.FirstOrDefault(playlist => playlist.PlaylistName == ActiveModPreset!.AssociatedPlaylist);
                                    if (associatedPlaylist is not null)
                                    {
                                        associatedPlaylist.Mods.Add(new(modData));
                                        SaveChanges("playlist");
                                    }
                                }
                                Log.Debug($"Added mod {modData.ModName}");
                            }
                            else
                            {
                                alreadyPresentMods.Add(modData.ModName!);
                            }
                        }
                        scrollActionMessage = new(Utils.MoveTarget.Preset, selectedItems[^1]);
                        Messenger.Send(scrollActionMessage);
                        if (alreadyPresentMods.Count > 0)
                        {
                            Log.Debug($"Mods already present: [{string.Join(", ", alreadyPresentMods)}]");
                            string messageText = Resources.Resources.ModsAlreadyActiveMessageBoxText + Environment.NewLine + Environment.NewLine;
                            foreach (string name in alreadyPresentMods)
                            {
                                messageText += name + Environment.NewLine;
                            }
                            MessageBox.Show(messageText, Resources.Resources.ModsAlreadyActiveMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        }
                        if (alreadyPresentMods.Count != selectedItems.Count)
                        {
                            IsPresetChanged = true;
                        }
                        Log.Information("Mods added");
                        if (_appSettings!.PresetModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.AddMod))
                        {
                            SaveChanges("presetSaveOnEvent");
                        }
                        else
                        {
                            _presetModsSaveTimer?.Start();
                        }
                    }
                    else
                    {
                        Log.Error("No mods added: no preset selected");
                        _ = MessageBox.Show(Resources.Resources.NoPresetSelectedErrorMessage, Resources.Resources.NoPresetSelectedErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Remove a mod.
        /// </summary>
        /// <param name="action">Where to remove the mod from.</param>
        [RelayCommand]
        private void RemoveMod(string action)
        {
            if (!IsGameRunning)
            {
                Log.Information("Removing mods...");
                ResetSearchMessage resetSearchMessage;
                CurrentSelectionMessage selectionMessage;
                if (action is "remove")
                {
                    Log.Debug("Resetting active mods search...");
                    resetSearchMessage = new(Utils.Source.Active);
                    Messenger.Send(resetSearchMessage);
                    Search("_active");
                }
                else
                {
                    if (ActiveModPreset is not null)
                    {
                        Log.Debug("Resetting preset mods search...");
                        resetSearchMessage = new(Utils.Source.Preset);
                        Messenger.Send(resetSearchMessage);
                        Search("_preset");
                    }
                }
                Log.Debug("Retrieving currently selected items...");
                if (action is "remove")
                {
                    Log.Information("Removing mods from active mods list...");
                    selectionMessage = new(Utils.Source.Active, Utils.SelectionDataType.ItemsList);
                    foreach (ModData modData in ((CurrentSelectionResult)Messenger.Send(selectionMessage)).CurrentSelection!)
                    {
                        ActiveMods.Remove(modData);
                        ActiveModsSearch.Remove(modData);
                        Log.Debug($"Removed mod {modData.ModName}");
                    }
                    IsChanged = true;
                    Log.Information("Mods removed");
                    if (_appSettings!.ActiveModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.RemoveMod))
                    {
                        SaveChanges("activeModsSaveOnEvent");
                    }
                    else
                    {
                        _activeModsSaveTimer?.Start();
                    }
                }
                else if (action is "presetRemove")
                {
                    if (ActiveModPreset is not null)
                    {
                        Log.Information("Removing mods from preset mods list...");
                        selectionMessage = new(Utils.Source.Preset, Utils.SelectionDataType.ItemsList);
                        foreach (ModData modData in ((CurrentSelectionResult)Messenger.Send(selectionMessage)).CurrentSelection!)
                        {
                            ActiveModPreset!.PresetMods.Remove(modData);
                            ActiveModPreset!.PresetModsSearch.Remove(modData);
                            if (_appSettings.PlaylistsSettings.SyncPlaylistsWithAssociatedPreset && !string.IsNullOrWhiteSpace(ActiveModPreset!.AssociatedPlaylist))
                            {
                                Playlist? associatedPlaylist = Playlists.FirstOrDefault(playlist => playlist.PlaylistName == ActiveModPreset!.AssociatedPlaylist);
                                if (associatedPlaylist is not null)
                                {
                                    ActiveMod? mod = associatedPlaylist.Mods.FirstOrDefault(modInfo => modInfo.Id == modData.ModId);
                                    if (mod is not null)
                                    {
                                        associatedPlaylist.Mods.Remove(mod);
                                        SaveChanges("playlist");
                                    }
                                }
                            }
                            Log.Debug($"Removed mod {modData.ModName}");
                        }
                        IsPresetChanged = true;
                        Log.Information("Mods removed");
                        if (_appSettings!.ActiveModsSaveSettings.SaveOnEvents.HasFlag(Settings.SaveEvents.RemoveMod))
                        {
                            SaveChanges("presetSaveOnEvent");
                        }
                        else
                        {
                            _presetModsSaveTimer?.Start();
                        }
                    }
                    else
                    {
                        Log.Error("No mods removed: no preset selected");
                        _ = MessageBox.Show(Resources.Resources.NoPresetSelectedErrorMessage, Resources.Resources.NoPresetSelectedErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        #endregion
        /// <summary>
        /// Saves changes to a mod configuration.
        /// </summary>
        /// <param name="param">Configuration to save.</param>
        [RelayCommand]
        private void SaveChanges(string param)
        {
            if (!IsGameRunning)
            {
                Log.Information("Saving changes...");
                if (param is "activeMods")
                {
                    if (_activeModsSaveTimer is not null)
                    {
                        _activeModsSaveTimer.Stop();
                        Log.Debug("Timer stopped");
                    }
                    if (IsChanged)
                    {
                        string enabledModsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sins2\\settings");
                        FileStream originalEnabledModsFile = new(Path.Combine(enabledModsFilePath, ".enabled_mods"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                        FileStream backupEnabledModsFile = new(Path.Combine(enabledModsFilePath, ".enabled_mods.old"), FileMode.Create, FileAccess.Write, FileShare.None);
                        originalEnabledModsFile.CopyTo(backupEnabledModsFile);
                        backupEnabledModsFile.Dispose();
                        originalEnabledModsFile.Dispose();
                        Log.Debug("Enabled mods file backed up");
                        List<ActiveMod> activeMods = [];
                        foreach (ModData mod in ActiveMods)
                        {
                            activeMods.Add(new ActiveMod(mod.ModId, mod.ModName!, mod.Version!));
                        }
                        ActiveModsMetadata metadata = new(activeMods);
                        using FileStream jsonFileStream = new(Path.Combine(enabledModsFilePath, ".enabled_mods"), FileMode.Create, FileAccess.Write, FileShare.None);
                        Log.Debug("Enabled mods file opened");
                        JsonSerializer.Serialize(jsonFileStream, metadata);
                        Log.Debug("Enabled mods file updated");
                        MessageBox.Show(Resources.Resources.ActiveModsConfigurationSavedMessageBoxText, Resources.Resources.ActiveModsConfigurationSavedMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        IsChanged = false;
                    }
                }
                else if (param is "preset")
                {
                    if (IsPresetChanged)
                    {
                        if (_presetModsSaveTimer is not null)
                        {
                            _presetModsSaveTimer.Stop();
                            Log.Debug("Timer stopped");
                        }
                        string presetFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preset");
                        if (!Directory.Exists(presetFolderPath))
                        {
                            _ = Directory.CreateDirectory(presetFolderPath);
                        }
                        using FileStream presetsFile = new(Path.Combine(presetFolderPath, "presets.json"), FileMode.Create, FileAccess.Write, FileShare.None);
                        Log.Debug("Preset file opened");
                        JsonSerializer.Serialize(presetsFile, Presets, jsonOptions);
                        Log.Debug("Presets file updated");
                        MessageBox.Show(Resources.Resources.ActiveModsConfigurationSavedMessageBoxText, Resources.Resources.ActiveModsConfigurationSavedMessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        IsPresetChanged = false;
                    }
                }
                else if (param is "activeModsAutosave" or "activeModsSaveOnLoad" or "activeModsSaveOnEvent")
                {
                    if (param is "activeModsSaveOnLoad" or "activeModsSaveOnEvent")
                    {
                        _activeModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    string enabledModsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sins2\\settings");
                    FileStream originalEnabledModsFile = new(Path.Combine(enabledModsFilePath, ".enabled_mods"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    FileStream backupEnabledModsFile = new(Path.Combine(enabledModsFilePath, ".enabled_mods.old"), FileMode.Create, FileAccess.Write, FileShare.None);
                    originalEnabledModsFile.CopyTo(backupEnabledModsFile);
                    backupEnabledModsFile.Dispose();
                    originalEnabledModsFile.Dispose();
                    Log.Debug("Enabled mods file backed up");
                    List<ActiveMod> activeMods = [];
                    foreach (ModData mod in ActiveMods)
                    {
                        activeMods.Add(new ActiveMod(mod.ModId, mod.ModName!, mod.Version!));
                    }
                    ActiveModsMetadata metadata = new(activeMods);
                    using FileStream jsonFileStream = new(Path.Combine(enabledModsFilePath, ".enabled_mods"), FileMode.Create, FileAccess.Write, FileShare.None);
                    Log.Debug("Enabled mods file opened");
                    JsonSerializer.Serialize(jsonFileStream, metadata);
                    Log.Debug("Enabled mods file updated");
                    IsChanged = false;
                }
                else if (param is "presetRemove" or "presetAdd" or "presetAutosave" or "presetSaveOnEvent")
                {
                    if (param is "presetRemove" or "presetSaveOnEvent")
                    {
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    string presetFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preset");
                    if (!Directory.Exists(presetFolderPath))
                    {
                        _ = Directory.CreateDirectory(presetFolderPath);
                    }
                    using FileStream presetsFile = new(Path.Combine(presetFolderPath, "presets.json"), FileMode.Create, FileAccess.Write, FileShare.None);
                    Log.Debug("Preset file opened");
                    JsonSerializer.Serialize(presetsFile, Presets, jsonOptions);
                    Log.Debug("Preset file updated");
                    IsPresetChanged = false;
                }
                else if (param is "playlist")
                {
                    string playlistsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sins2\\settings\\mod_playlists.json");
                    using FileStream playlistsFile = new(playlistsFilePath, FileMode.Truncate, FileAccess.Write, FileShare.None);
                    Log.Debug("Playlists file opened");
                    PlaylistsMetadata metadata = new()
                    {
                        Playlists = [.. Playlists]
                    };
                    JsonSerializer.Serialize(playlistsFile, metadata, jsonOptions);
                    Log.Debug("Playlists file updated");

                }
                Log.Information("Changes saved");
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        #region Add\remove\load preset methods
        /// <summary>
        /// Creates an empty preset.
        /// </summary>
        [RelayCommand]
        private void NewPreset()
        {
            if (!IsGameRunning)
            {
                Log.Information("Creating new preset...");
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        IsPresetChanged = false;
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                OpenWindowMessage message = new(typeof(AddPresetWindow));
                OpenWindowResult result = Messenger.Send(message);
                if (result.Result is true)
                {
                    NewPresetViewmodel vm = (NewPresetViewmodel)result.Viewmodel;
                    if (!Presets.Any(preset => preset.PresetName == vm.NewPresetName))
                    {
                        if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                        {
                            Playlist newPlaylist = new(vm.NewPreset!);
                            if (!Playlists.Any(playlist => playlist.PlaylistName == vm.NewPresetName))
                            {
                                Playlists.Add(newPlaylist);
                                SaveChanges("playlist");
                                vm.NewPreset!.AssociatedPlaylist = newPlaylist.PlaylistName;
                            }
                            else
                            {
                                if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                {
                                    OpenWindowMessage openWindowMessage = new(typeof(RenamePlaylistWindow));
                                    OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                    if (result2.Result is true)
                                    {
                                        NewPresetViewmodel addVm = (NewPresetViewmodel)result2.Viewmodel;
                                        if (!Playlists.Any(playlist => playlist.PlaylistName == addVm.NewPresetName))
                                        {
                                            newPlaylist.PlaylistName = addVm.NewPresetName;
                                            Playlists.Add(newPlaylist);
                                            Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                            SaveChanges("playlist");
                                            vm.NewPreset!.AssociatedPlaylist = newPlaylist.PlaylistName;
                                            Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {vm.NewPreset!.PresetName}");
                                        }
                                        else
                                        {
                                            Log.Error($"Playlist {vm.NewPresetName} was not added: already exists");
                                            _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    Log.Error($"Playlist {vm.NewPresetName} was not added: already exists");
                                }
                            }
                        }
                        Presets.Add(vm.NewPreset!);
                        SaveChanges("presetAdd");
                        SetActivePresetMessage setPresetMessage = new();
                        _ = Messenger.Send(setPresetMessage);
                        Log.Information($"New preset {vm.NewPresetName} created");
                    }
                    else
                    {
                        Log.Error("Preset creation failed: preset already exists");
                        _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    Log.Warning("Preset creation cancelled");
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Removes a preset.
        /// </summary>
        /// <param name="preset">Preset to be removed.</param>
        [RelayCommand]
        private void RemovePreset(ModPreset preset)
        {
            if (!IsGameRunning)
            {
                if (MessageBox.Show(Resources.Resources.RemovePresetConfirmationMessageBoxText, Resources.Resources.RemovePresetConfirmationMessageBoxCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                {
                    Log.Information($"Removing preset {preset.PresetName}...");
                    IsPresetChanged = false;
                    Presets.Remove(preset);
                    SaveChanges("presetRemove");
                    Log.Information("Preset removed");
                    if (_appSettings.PlaylistsSettings.SyncPlaylistsWithAssociatedPreset && !string.IsNullOrWhiteSpace(preset.AssociatedPlaylist))
                    {
                        Playlist? associatedPlaylist = Playlists.FirstOrDefault(playlist => playlist.PlaylistName == preset.AssociatedPlaylist);
                        if (associatedPlaylist is not null)
                        {
                            Playlists.Remove(associatedPlaylist);
                            Log.Debug($"Playlist {associatedPlaylist.PlaylistName} associated with preset {preset.PresetName} removed");
                            SaveChanges("playlist");
                        }
                    }
                    Log.Debug("Resetting preset mods search...");
                    ResetSearchMessage resetMessage = new(Utils.Source.Preset);
                    _ = Messenger.Send(resetMessage);
                    if (Presets.Count is 0)
                    {
                        ActiveModPreset = null;
                        ActiveModPresetBackup = null;
                    }
                    _presetModsSaveTimer?.Stop();
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Load a preset in the active mods.
        /// </summary>
        [RelayCommand]
        private void LoadPreset()
        {
            if (!IsGameRunning)
            {
                Log.Information("Loading preset...");
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                if (MessageBox.Show(Resources.Resources.LoadPresetConfirmationMessageBoxText, Resources.Resources.LoadPresetConfirmationMessageBoxCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                {
                    ActiveMods = ActiveModPreset!.PresetMods;
                    Log.Debug("Showing active mods...");
                    ShowActiveModsMessage showMessage = new();
                    _ = Messenger.Send(showMessage);
                    Log.Debug("Resetting active mods list search...");
                    ResetSearchMessage resetMessage = new(Utils.Source.Active);
                    _ = Messenger.Send(resetMessage);
                    Search("_active");
                    Log.Information("Preset loaded");
                    if (_appSettings!.PresetModsSaveSettings.SaveOnPresetLoad)
                    {
                        SaveChanges("activeModsSaveOnLoad");
                        IsChanged = false;
                    }
                    else
                    {
                        IsChanged = true;
                        _activeModsSaveTimer?.Start();
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        #endregion
        /// <summary>
        /// Filters a list.
        /// </summary>
        /// <param name="searchValue">Searched value.</param>
        [RelayCommand]
        private void Search(string searchValue)
        {
            if (searchValue.StartsWith('_'))
            {
                switch (searchValue[1..])
                {
                    case "available":
                        AvailableModsSearch = [with(AvailableMods)];
                        break;
                    case "active":
                        ActiveModsSearching = false;
                        ActiveModsSearch = [with(ActiveMods)];
                        break;
                    case "preset":
                        ActiveModPreset!.PresetModSearching = false;
                        ActiveModPreset!.PresetModsSearch = [with(ActiveModPreset!.PresetMods)];
                        break;
                }

            }
            else
            {
                string searchedText = searchValue[..searchValue.IndexOf('_')];
                string source = searchValue[(searchValue.IndexOf('_') + 1)..];
                if (source is "available")
                {
                    Log.Debug($"Searching {searchedText} in available mods list...");
                    AvailableModsSearch = [with(AvailableMods.Where(mod => mod.ModName!.Contains(searchedText)))];
                }
                else if (source is "active")
                {
                    Log.Debug($"Searching {searchedText} in active mods list...");
                    ActiveModsSearching = true;
                    ActiveModsSearch = [with(ActiveMods.Where(mod => mod.ModName!.Contains(searchedText)))];
                }
                else if (source is "preset")
                {
                    Log.Debug($"Searching {searchedText} in preset mods list...");
                    ActiveModPreset!.PresetModSearching = true;
                    ActiveModPreset!.PresetModsSearch = [with(ActiveModPreset!.PresetMods.Where(mod => mod.ModName!.Contains(searchedText)))];
                }
            }
        }
        #region Import\export\create from active\merge preset methods
        /// <summary>
        /// Imports a preset from file.
        /// </summary>
        [RelayCommand]
        private void ImportPreset()
        {
            if (!IsGameRunning)
            {
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                OpenWindowMessage openWindowMessage = new(typeof(ImportExportPresetWindow), new ImportExportPresetViewmodel("import"));
                OpenWindowResult result = Messenger.Send(openWindowMessage);
                if (result.Result is true)
                {
                    int presetsOriginalCount = Presets.Count;
                    ImportExportPresetViewmodel vm = (ImportExportPresetViewmodel)result.Viewmodel;
                    using FileStream presetJsonStream = new(vm.PresetJsonFilePath!, FileMode.Open, FileAccess.Read, FileShare.None);
                    Log.Debug("Preset descriptor file opened");
                    using JsonDocument document = JsonDocument.Parse(presetJsonStream);
                    if (document.RootElement.ValueKind is JsonValueKind.Array)
                    {
                        Log.Information("Importing multiple presets...");
                        List<ModPreset> newPresets = [];
                        foreach (JsonElement importedPreset in document.RootElement.EnumerateArray())
                        {
                            newPresets.Add(new(importedPreset));
                        }
                        foreach (ModPreset preset in newPresets)
                        {
                            IEnumerable<ModData> differences = preset.PresetMods.ExceptBy(AvailableMods.Select(mod => mod.ModId), (mod) => mod.ModId);
                            if (differences.Any())
                            {
                                Log.Debug($"{differences.Count()} mods are not installed");
                                Log.Debug($"Mods not installed: [{string.Join(", ", differences)}]");
                                string messageText = Resources.Resources.ModsNotInstalledWarningMessage
                                    + " " + preset.PresetName + Environment.NewLine + Environment.NewLine
                                    + "Mods:" + Environment.NewLine + Environment.NewLine;
                                foreach (ModData mod in differences)
                                {
                                    messageText += mod.ModName + Environment.NewLine;
                                    preset.PresetMods.Remove(mod);
                                }
                                _ = MessageBox.Show(messageText, Resources.Resources.ModsNotInstalledWarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                            foreach (ModData mod in preset.PresetMods)
                            {
                                if (!mod.ModPath!.Contains(_modFilesPath!))
                                {
                                    string modFolder = mod.ModPath[(mod.ModPath.LastIndexOf(Path.DirectorySeparatorChar) + 1)..];
                                    mod.ModPath = Path.Combine(_modFilesPath!, modFolder);
                                    Log.Debug($"Corrected mod files path for mod {mod.ModName}");
                                }
                            }
                            if (!Presets.Any(set => set.PresetName == preset.PresetName))
                            {
                                preset.PresetModsSearch = [with(preset.PresetMods)];
                                Presets.Add(preset);
                                if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                                {
                                    Playlist newPlaylist = new(preset);
                                    if (!Playlists.Any(playlist => playlist.PlaylistName == preset.PresetName))
                                    {
                                        Playlists.Add(newPlaylist);
                                        SaveChanges("playlist");
                                        preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                    }
                                    else
                                    {
                                        if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                        {
                                            openWindowMessage = new(typeof(RenamePlaylistWindow));
                                            OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                            if (result2.Result is true)
                                            {
                                                NewPresetViewmodel addVm = (NewPresetViewmodel)result2.Viewmodel;
                                                if (!Playlists.Any(playlist => playlist.PlaylistName == addVm.NewPresetName))
                                                {
                                                    newPlaylist.PlaylistName = addVm.NewPresetName;
                                                    Playlists.Add(newPlaylist);
                                                    Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                                    SaveChanges("playlist");
                                                    preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                    Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {preset.PresetName}");
                                                }
                                                else
                                                {
                                                    Log.Error($"Playlist {preset.PresetName} was not added: already exists");
                                                    _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Log.Error($"Playlist {preset.PresetName} was not added: already exists");
                                        }
                                    }
                                }
                                Log.Debug($"Added preset {preset.PresetName}");
                            }
                            else
                            {
                                if (MessageBox.Show(Resources.Resources.PresetAlreadyExistsNewNameWarningMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                {
                                    openWindowMessage = new(typeof(AddPresetWindow));
                                    result = Messenger.Send(openWindowMessage);
                                    if (result.Result is true)
                                    {
                                        NewPresetViewmodel addVm = (NewPresetViewmodel)result.Viewmodel;
                                        if (!Presets.Any(preset => preset.PresetName == addVm.NewPresetName))
                                        {
                                            preset.PresetName = addVm.NewPresetName!;
                                            Log.Debug($"Preset name changed to {addVm.NewPresetName}");
                                            preset.PresetModsSearch = [with(preset.PresetMods)];
                                            Presets.Add(preset);
                                            Log.Debug($"Added preset {preset.PresetName}");
                                            if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                                            {
                                                Playlist newPlaylist = new(preset);
                                                if (!Playlists.Any(playlist => playlist.PlaylistName == preset.PresetName))
                                                {
                                                    Playlists.Add(newPlaylist);
                                                    SaveChanges("playlist");
                                                    preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                }
                                                else
                                                {
                                                    if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                                    {
                                                        openWindowMessage = new(typeof(RenamePlaylistWindow));
                                                        OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                                        if (result2.Result is true)
                                                        {
                                                            NewPresetViewmodel addVm2 = (NewPresetViewmodel)result2.Viewmodel;
                                                            if (!Playlists.Any(playlist => playlist.PlaylistName == addVm2.NewPresetName))
                                                            {
                                                                newPlaylist.PlaylistName = addVm2.NewPresetName;
                                                                Playlists.Add(newPlaylist);
                                                                Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                                                SaveChanges("playlist");
                                                                preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                                Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {preset.PresetName}");
                                                            }
                                                            else
                                                            {
                                                                Log.Error($"Playlist {preset.PresetName} was not added: already exists");
                                                                _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Log.Error($"Playlist {preset.PresetName} was not added: already exists");
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Log.Error($"Preset {preset.PresetName} was not added: already exists");
                                            _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    Log.Warning($"Preset {preset.PresetName} was not added: operation cancelled by user");
                                }
                            }
                        }
                        if (Presets.Count != presetsOriginalCount)
                        {
                            Log.Debug("Setting active preset...");
                            SetActivePresetMessage activePresetMessage = new();
                            _ = Messenger.Send(activePresetMessage);
                            Log.Debug("Showing presets...");
                            ShowPresetsMessage showPresetsMessage = new();
                            _ = Messenger.Send(showPresetsMessage);
                            IsPresetChanged = false;
                            SaveChanges("presetAdd");
                            Search("_preset");
                            Log.Information("Presets added");
                        }
                    }
                    else
                    {
                        Log.Information("Importing preset...");
                        _ = presetJsonStream.Seek(0, SeekOrigin.Begin);
                        ModPreset newPreset = JsonSerializer.Deserialize<ModPreset>(presetJsonStream)!;
                        IEnumerable<ModData> differences = newPreset.PresetMods.ExceptBy(AvailableMods.Select(mod => mod.ModId), (mod) => mod.ModId);
                        if (differences.Any())
                        {
                            Log.Debug($"{differences.Count()} mods are not installed");
                            Log.Debug($"Mods not installed: [{string.Join(", ", differences)}]");
                            string messageText = Resources.Resources.ModsNotInstalledWarningMessage + Environment.NewLine + Environment.NewLine;
                            foreach (ModData mod in differences)
                            {
                                messageText += mod.ModName + Environment.NewLine;
                                newPreset.PresetMods.Remove(mod);
                            }
                            _ = MessageBox.Show(messageText, Resources.Resources.ModsNotInstalledWarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        foreach (ModData mod in newPreset.PresetMods)
                        {
                            if (!mod.ModPath!.Contains(_modFilesPath!))
                            {
                                string modFolder = mod.ModPath[(mod.ModPath.LastIndexOf(Path.DirectorySeparatorChar) + 1)..];
                                mod.ModPath = Path.Combine(_modFilesPath!, modFolder);
                                Log.Debug($"Corrected mod files path for mod {mod.ModName}");
                            }
                        }
                        if (!Presets.Any(preset => preset.PresetName == newPreset.PresetName))
                        {
                            newPreset.PresetModsSearch = [with(newPreset.PresetMods)];
                            Presets.Add(newPreset);
                            Log.Debug($"Added preset {newPreset.PresetName}");
                            if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                            {
                                Playlist newPlaylist = new(newPreset);
                                if (!Playlists.Any(playlist => playlist.PlaylistName == newPreset.PresetName))
                                {
                                    Playlists.Add(newPlaylist);
                                    SaveChanges("playlist");
                                    newPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                }
                                else
                                {
                                    if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                    {
                                        openWindowMessage = new(typeof(RenamePlaylistWindow));
                                        OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                        if (result2.Result is true)
                                        {
                                            NewPresetViewmodel addVm2 = (NewPresetViewmodel)result2.Viewmodel;
                                            if (!Playlists.Any(playlist => playlist.PlaylistName == addVm2.NewPresetName))
                                            {
                                                newPlaylist.PlaylistName = addVm2.NewPresetName;
                                                Playlists.Add(newPlaylist);
                                                Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                                SaveChanges("playlist");
                                                newPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {newPreset.PresetName}");
                                            }
                                            else
                                            {
                                                Log.Error($"Playlist {newPreset.PresetName} was not added: already exists");
                                                _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Log.Error($"Playlist {newPreset.PresetName} was not added: already exists");
                                    }
                                }
                            }
                            Log.Debug("Setting active preset...");
                            SetActivePresetMessage activePresetMessage = new();
                            _ = Messenger.Send(activePresetMessage);
                            Log.Debug("Showing presets...");
                            ShowPresetsMessage showPresetsMessage = new();
                            _ = Messenger.Send(showPresetsMessage);
                            IsPresetChanged = false;
                            SaveChanges("presetAdd");
                            Search("_preset");
                        }
                        else
                        {
                            if (MessageBox.Show(Resources.Resources.PresetAlreadyExistsNewNameWarningMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                            {
                                openWindowMessage = new(typeof(AddPresetWindow));
                                result = Messenger.Send(openWindowMessage);
                                if (result.Result is true)
                                {
                                    NewPresetViewmodel addVm = (NewPresetViewmodel)result.Viewmodel;
                                    if (!Presets.Any(preset => preset.PresetName == addVm.NewPresetName))
                                    {
                                        Log.Debug($"Preset name changed to {addVm.NewPresetName}");
                                        newPreset.PresetName = addVm.NewPresetName!;
                                        newPreset.PresetModsSearch = [with(newPreset.PresetMods)];
                                        Presets.Add(newPreset);
                                        Log.Debug($"Added preset {newPreset.PresetName}");
                                        if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                                        {
                                            Playlist newPlaylist = new(newPreset);
                                            if (!Playlists.Any(playlist => playlist.PlaylistName == newPreset.PresetName))
                                            {
                                                Playlists.Add(newPlaylist);
                                                SaveChanges("playlist");
                                                newPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                            }
                                            else
                                            {
                                                if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                                {
                                                    openWindowMessage = new(typeof(RenamePlaylistWindow));
                                                    OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                                    if (result2.Result is true)
                                                    {
                                                        NewPresetViewmodel addVm2 = (NewPresetViewmodel)result2.Viewmodel;
                                                        if (!Playlists.Any(playlist => playlist.PlaylistName == addVm2.NewPresetName))
                                                        {
                                                            newPlaylist.PlaylistName = addVm2.NewPresetName;
                                                            Playlists.Add(newPlaylist);
                                                            Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                                            SaveChanges("playlist");
                                                            newPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                            Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {newPreset.PresetName}");
                                                        }
                                                        else
                                                        {
                                                            Log.Error($"Playlist {newPreset.PresetName} was not added: already exists");
                                                            _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    Log.Error($"Playlist {newPreset.PresetName} was not added: already exists");
                                                }
                                            }
                                        }
                                        Log.Debug("Setting active preset...");
                                        SetActivePresetMessage activePresetMessage = new();
                                        _ = Messenger.Send(activePresetMessage);
                                        Log.Debug("Showing presets...");
                                        ShowPresetsMessage showPresetsMessage = new();
                                        _ = Messenger.Send(showPresetsMessage);
                                        IsPresetChanged = false;
                                        SaveChanges("presetAdd");
                                        Search("_preset");
                                    }
                                    else
                                    {
                                        Log.Error($"Preset {newPreset.PresetName} was not added: already exists");
                                        _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                                else
                                {
                                    Log.Warning($"Preset {newPreset.PresetName} was not added: operation cancelled by user");
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Exports a preset.
        /// </summary>
        /// <param name="active">Indicates whether the active mod preset should be exported.</param>
        [RelayCommand]
        private void ExportPreset(bool active)
        {
            if (!IsGameRunning)
            {
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                if (active)
                {
                    Log.Information("Exporting active preset...");
                    OpenWindowMessage openWindowMessage = new(typeof(ImportExportPresetWindow), new ImportExportPresetViewmodel("export_active"));
                    OpenWindowResult result = Messenger.Send(openWindowMessage);
                    ModPreset preset = ActiveModPreset!;
                    if (result.Result is true)
                    {
                        ImportExportPresetViewmodel vm = (ImportExportPresetViewmodel)result.Viewmodel;
                        string path = Path.Combine(vm.PresetJsonFilePath!, vm.PresetName + ".json");
                        if (!File.Exists(path))
                        {
                            using FileStream presetJsonFile = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                            JsonSerializer.Serialize(presetJsonFile, preset, jsonOptions);
                            Log.Debug($"Preset json file created at {Path.GetDirectoryName(path)} with the name {Path.GetFileName(path)}");
                            _ = MessageBox.Show(Resources.Resources.ExportCompleteMessageText, Resources.Resources.ExportCompleteMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                            Log.Information("Preset exported");
                        }
                        else
                        {
                            if (MessageBox.Show(Resources.Resources.FileAlreadyExistsWarningMessage, Resources.Resources.FileAlreadyExistsWarningTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                            {
                                using FileStream presetJsonFile = new(path, FileMode.Truncate, FileAccess.Write, FileShare.None);
                                JsonSerializer.Serialize(presetJsonFile, preset, jsonOptions);
                                Log.Debug($"Preset json file created at {Path.GetDirectoryName(path)} with the name {Path.GetFileName(path)}");
                                _ = MessageBox.Show(Resources.Resources.ExportCompleteMessageText, Resources.Resources.ExportCompleteMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                Log.Information("Preset exported");
                            }
                            else
                            {
                                Log.Warning("Export cancelled: file already exists");
                            }
                        }
                    }
                    else
                    {
                        Log.Warning("Export cancelled: cancelled by user");
                    }
                }
                else
                {
                    Log.Information("Exporting presets...");
                    OpenWindowMessage openWindowMessage = new(typeof(PresetSelectionWindow));
                    OpenWindowResult result = Messenger.Send(openWindowMessage);
                    if (result.Result is true)
                    {
                        List<ModPreset> selectedPresets = [.. ((PresetSelectionViewmodel)result.Viewmodel).SelectedPresets];
                        Log.Debug($"Selected presets: {string.Join(", ", selectedPresets)}");
                        openWindowMessage = new(typeof(ImportExportPresetWindow), new ImportExportPresetViewmodel("export"));
                        result = Messenger.Send(openWindowMessage);
                        if (result.Result is true)
                        {
                            ImportExportPresetViewmodel vm = (ImportExportPresetViewmodel)result.Viewmodel;
                            string path = Path.Combine(vm.PresetJsonFilePath!, vm.PresetName + ".json");
                            if (!File.Exists(path))
                            {
                                using FileStream presetJsonFile = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                                JsonSerializer.Serialize(presetJsonFile, selectedPresets, jsonOptions);
                                Log.Debug($"Preset json file created at {Path.GetDirectoryName(path)} with the name {Path.GetFileName(path)}");
                                _ = MessageBox.Show(Resources.Resources.ExportCompleteMessageText, Resources.Resources.ExportCompleteMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                Log.Information("Presets exported");
                            }
                            else
                            {
                                if (MessageBox.Show(Resources.Resources.FileAlreadyExistsWarningMessage, Resources.Resources.FileAlreadyExistsWarningTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                                {
                                    using FileStream presetJsonFile = new(path, FileMode.Truncate, FileAccess.Write, FileShare.None);
                                    JsonSerializer.Serialize(presetJsonFile, selectedPresets, jsonOptions);
                                    Log.Debug($"Preset json file created at {Path.GetDirectoryName(path)} with the name {Path.GetFileName(path)}");
                                    _ = MessageBox.Show(Resources.Resources.ExportCompleteMessageText, Resources.Resources.ExportCompleteMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                    Log.Information("Presets exported");
                                }
                                else
                                {
                                    Log.Warning("Export cancelled: file already exists");
                                }
                            }
                        }
                    }
                    else
                    {
                        Log.Warning("Export cancelled: cancelled by user");
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creates a preset from the active mod list.
        /// </summary>
        [RelayCommand]
        private void CreatePresetFromActiveMods()
        {
            if (!IsGameRunning)
            {
                Log.Information("Creating preset from active mods...");
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                OpenWindowMessage openWindowMessage = new(typeof(AddPresetWindow));
                OpenWindowResult result = Messenger.Send(openWindowMessage);
                if (result.Result is true)
                {
                    NewPresetViewmodel vm = (NewPresetViewmodel)result.Viewmodel;
                    vm.NewPreset!.PresetMods = [with(ActiveMods)];
                    vm.NewPreset!.PresetModsSearch = [with(ActiveMods)];
                    if (!Presets.Any(preset => preset.PresetName == vm.NewPreset.PresetName))
                    {
                        Presets.Add(vm.NewPreset!);
                        Log.Debug($"Preset {vm.NewPresetName} created");
                        SaveChanges("presetAdd");
                        if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                        {
                            Playlist newPlaylist = new(vm.NewPreset);
                            if (!Playlists.Any(playlist => playlist.PlaylistName == vm.NewPreset.PresetName))
                            {
                                Playlists.Add(newPlaylist);
                                SaveChanges("playlist");
                                vm.NewPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                            }
                            else
                            {
                                if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                {
                                    openWindowMessage = new(typeof(RenamePlaylistWindow));
                                    OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                    if (result2.Result is true)
                                    {
                                        NewPresetViewmodel addVm2 = (NewPresetViewmodel)result2.Viewmodel;
                                        if (!Playlists.Any(playlist => playlist.PlaylistName == addVm2.NewPresetName))
                                        {
                                            newPlaylist.PlaylistName = addVm2.NewPresetName;
                                            Playlists.Add(newPlaylist);
                                            Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                            SaveChanges("playlist");
                                            vm.NewPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                            Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {vm.NewPreset.PresetName}");
                                        }
                                        else
                                        {
                                            Log.Error($"Playlist {vm.NewPreset.PresetName} was not added: already exists");
                                            _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    Log.Error($"Playlist {vm.NewPreset.PresetName} was not added: already exists");
                                }
                            }
                        }
                        Log.Debug("Setting active preset...");
                        SetActivePresetMessage activePresetMessage = new();
                        _ = Messenger.Send(activePresetMessage);
                        Log.Debug("Showing presets...");
                        ShowPresetsMessage showPresetsMessage = new();
                        _ = Messenger.Send(showPresetsMessage);
                        Log.Debug("Resetting preset search...");
                        ResetSearchMessage resetSearchMessage = new(Utils.Source.Preset);
                        _ = Messenger.Send(resetSearchMessage);
                        Search("_preset");
                        Log.Information("Preset created");
                    }
                    else
                    {
                        if (MessageBox.Show(Resources.Resources.PresetAlreadyExistsNewNameWarningMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                        {
                            openWindowMessage = new(typeof(AddPresetWindow));
                            result = Messenger.Send(openWindowMessage);
                            if (result.Result is true)
                            {
                                NewPresetViewmodel addVm = (NewPresetViewmodel)result.Viewmodel;
                                if (!Presets.Any(preset => preset.PresetName == addVm.NewPresetName))
                                {
                                    vm.NewPreset.PresetName = addVm.NewPresetName!;
                                    Log.Debug($"Preset name changed to {addVm.NewPresetName}");
                                    vm.NewPreset.PresetModsSearch = [with(vm.NewPreset.PresetMods)];
                                    Presets.Add(vm.NewPreset);
                                    Log.Debug($"Added preset {vm.NewPreset.PresetName}");
                                    if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                                    {
                                        Playlist newPlaylist = new(vm.NewPreset);
                                        if (!Playlists.Any(playlist => playlist.PlaylistName == vm.NewPreset.PresetName))
                                        {
                                            Playlists.Add(newPlaylist);
                                            SaveChanges("playlist");
                                            vm.NewPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                        }
                                        else
                                        {
                                            if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                            {
                                                openWindowMessage = new(typeof(RenamePlaylistWindow));
                                                OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                                if (result2.Result is true)
                                                {
                                                    NewPresetViewmodel addVm2 = (NewPresetViewmodel)result2.Viewmodel;
                                                    if (!Playlists.Any(playlist => playlist.PlaylistName == addVm2.NewPresetName))
                                                    {
                                                        newPlaylist.PlaylistName = addVm2.NewPresetName;
                                                        Playlists.Add(newPlaylist);
                                                        Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                                        SaveChanges("playlist");
                                                        vm.NewPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                        Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {vm.NewPreset.PresetName}");
                                                    }
                                                    else
                                                    {
                                                        Log.Error($"Playlist {vm.NewPreset.PresetName} was not added: already exists");
                                                        _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Log.Error($"Playlist {vm.NewPreset.PresetName} was not added: already exists");
                                            }
                                        }
                                    }
                                    Log.Debug("Setting active preset...");
                                    SetActivePresetMessage activePresetMessage = new();
                                    _ = Messenger.Send(activePresetMessage);
                                    Log.Debug("Showing presets...");
                                    ShowPresetsMessage showPresetsMessage = new();
                                    _ = Messenger.Send(showPresetsMessage);
                                    Log.Debug("Resetting preset search...");
                                    ResetSearchMessage resetSearchMessage = new(Utils.Source.Preset);
                                    _ = Messenger.Send(resetSearchMessage);
                                    IsPresetChanged = false;
                                    SaveChanges("presetAdd");
                                    Search("_preset");
                                    Log.Information("Preset created");
                                }
                                else
                                {
                                    Log.Error($"Preset {vm.NewPreset.PresetName} was not added: already exists");
                                    _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                            else
                            {
                                Log.Warning($"Preset {vm.NewPreset.PresetName} was not added: operation cancelled by user");
                            }
                        }
                    }
                }
                else
                {
                    Log.Warning("Preset creation cancelled by user");
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Merges presets in a new one.
        /// </summary>
        [RelayCommand]
        private void MergePresets()
        {
            if (!IsGameRunning)
            {
                Log.Information("Merging presets...");
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                OpenWindowMessage openWindowMessage = new(typeof(PresetSelectionWindow));
                OpenWindowResult result = Messenger.Send(openWindowMessage);
                if (result.Result is true)
                {
                    PresetSelectionViewmodel vm = (PresetSelectionViewmodel)result.Viewmodel;
                    openWindowMessage = new(typeof(AddPresetWindow));
                    result = Messenger.Send(openWindowMessage);
                    if (result.Result is true)
                    {
                        NewPresetViewmodel newPresetViewmodel = (NewPresetViewmodel)result.Viewmodel;
                        if (!Presets.Any(preset => preset.PresetName == newPresetViewmodel.NewPresetName))
                        {
                            ModPreset mergedPreset = newPresetViewmodel.NewPreset!;
                            mergedPreset.MergePresets([.. vm.SelectedPresets]);
                            Presets.Add(mergedPreset);
                            Log.Debug($"Presets [{string.Join(", ", vm.SelectedPresets)}] merged in new preset {mergedPreset.PresetName}");
                            SaveChanges("presetAdd");
                            if (_appSettings!.PlaylistsSettings.NewPresetsAsPlaylists)
                            {
                                Playlist newPlaylist = new(mergedPreset);
                                if (!Playlists.Any(playlist => playlist.PlaylistName == mergedPreset.PresetName))
                                {
                                    Playlists.Add(newPlaylist);
                                    SaveChanges("playlist");
                                    mergedPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                }
                                else
                                {
                                    if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                                    {
                                        openWindowMessage = new(typeof(RenamePlaylistWindow));
                                        OpenWindowResult result2 = Messenger.Send(openWindowMessage);
                                        if (result2.Result is true)
                                        {
                                            NewPresetViewmodel addVm2 = (NewPresetViewmodel)result2.Viewmodel;
                                            if (!Playlists.Any(playlist => playlist.PlaylistName == addVm2.NewPresetName))
                                            {
                                                newPlaylist.PlaylistName = addVm2.NewPresetName;
                                                Playlists.Add(newPlaylist);
                                                Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                                SaveChanges("playlist");
                                                mergedPreset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                                Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {mergedPreset.PresetName}");
                                            }
                                            else
                                            {
                                                Log.Error($"Playlist {mergedPreset.PresetName} was not added: already exists");
                                                _ = MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsErrorMessageBoxText, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Log.Error($"Playlist {mergedPreset.PresetName} was not added: already exists");
                                    }
                                }
                            }
                            Log.Debug("Setting active preset...");
                            SetActivePresetMessage activePresetMessage = new();
                            _ = Messenger.Send(activePresetMessage);
                            Log.Debug("Showing presets...");
                            ShowPresetsMessage showPresetsMessage = new();
                            _ = Messenger.Send(showPresetsMessage);
                            Log.Debug("Resetting preset search...");
                            ResetSearchMessage resetSearchMessage = new(Utils.Source.Preset);
                            _ = Messenger.Send(resetSearchMessage);
                            Search("_preset");
                            Log.Information("Presets merged");
                        }
                        else
                        {
                            Log.Error("Merge cancelled: preset already exists");
                            _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        Log.Warning("Preset merging cancelled by the user");
                    }
                }
                else
                {
                    Log.Warning("Preset merging cancelled by the user");
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        #endregion
        /// <summary>
        /// Shows settings window.
        /// </summary>
        [RelayCommand]
        private void ShowSettings()
        {
            SettingsViewmodel vm = new(_appSettings!);
            OpenWindowMessage openWindowMessage = new(typeof(SettingsWindow), vm);
            OpenWindowResult result = Messenger.Send(openWindowMessage);
            if (result.Result is true)
            {
                SaveSettings(vm);
            }
        }

        /// <summary>
        /// Save settings to file.
        /// </summary>
        /// <param name="vm">Instance of <see cref="SettingsViewmodel"/> that contains the new settings.</param>
        /// <remarks><paramref name="vm"/> is <see langword="null"/> if the method is run outside of the settings window.</remarks>
        private void SaveSettings(SettingsViewmodel? vm = null)
        {
            if (vm is not null)
            {
                _appSettings!.ModIoSettings = vm.ModIoSettings;
                _appSettings!.ActiveModsSaveSettings = vm.ActiveModsSaveSettings;
                _appSettings!.PresetModsSaveSettings = vm.PresetModsSaveSettings;
                _appSettings!.PlaylistsSettings = vm.PlaylistsSettings;
                if (_appSettings!.ActiveModsSaveSettings.SaveAfterMinutes > 0)
                {
                    Log.Information("Timed saving for active mods list enabled, initializing timer...");
                    TimeSpan time = TimeSpan.FromMinutes(_appSettings!.ActiveModsSaveSettings.SaveAfterMinutes);
                    double milliseconds = TimeSpan.FromMinutes(_appSettings!.ActiveModsSaveSettings.SaveAfterMinutes).TotalMilliseconds;
                    if (_activeModsSaveTimer is null)
                    {
                        _activeModsSaveTimer = new(milliseconds)
                        {
                            AutoReset = false
                        };
                        _activeModsSaveTimer.Elapsed += ActiveModsSaveTimer_Elapsed;
                    }
                    else if (_activeModsSaveTimer.Interval != milliseconds)
                    {
                        _activeModsSaveTimer.Start();
                        _activeModsSaveTimer.Interval = milliseconds;
                        _activeModsSaveTimer.Stop();
                    }
                    Log.Information("Timer ready");
                }
                if (_appSettings!.PresetModsSaveSettings.SaveAfterMinutes > 0)
                {
                    Log.Information("Timed saving for preset mods list enabled, initializing timer...");
                    double milliseconds = TimeSpan.FromMinutes(_appSettings!.PresetModsSaveSettings.SaveAfterMinutes).TotalMilliseconds;
                    if (_presetModsSaveTimer is null)
                    {
                        _presetModsSaveTimer = new(milliseconds)
                        {
                            AutoReset = false
                        };
                        _presetModsSaveTimer.Elapsed += ActiveModsSaveTimer_Elapsed;
                    }
                    else if (_presetModsSaveTimer.Interval != milliseconds)
                    {
                        _presetModsSaveTimer.Start();
                        _presetModsSaveTimer.Interval = milliseconds;
                        _presetModsSaveTimer.Stop();
                    }
                    Log.Information("Timer ready");
                }
            }
            using FileStream settingsFile = new(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json"), FileMode.Create, FileAccess.Write, FileShare.None);
            Log.Debug("Settings file opened");
            JsonSerializer.Serialize(settingsFile, _appSettings, jsonOptions);
            Log.Debug("Settings file updated");
        }
        #region Playlist load\creation\conversion
        /// <summary>
        /// Loads a game playlist as preset.
        /// </summary>
        /// <param name="playlistData">Instance of <see cref="Playlist"/> that contains the playlist data.</param>
        [RelayCommand]
        private void LoadPlaylistAsPreset(Playlist playlistData)
        {
            if (!IsGameRunning)
            {
                ModPreset newPreset;
                SetActivePresetMessage setActivePresetMessage;
                ShowPresetsMessage showPresetsMessage;
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                if (!Presets.Any(preset => preset.PresetName == playlistData.PlaylistName))
                {
                    newPreset = new(playlistData.PlaylistName!, playlistData);
                    Presets.Add(newPreset);
                    Log.Debug($"Added preset {newPreset.PresetName}");
                    SaveChanges("presetAdd");
                    setActivePresetMessage = new();
                    _ = Messenger.Send(setActivePresetMessage);
                    showPresetsMessage = new();
                    _ = Messenger.Send(showPresetsMessage);
                }
                else
                {
                    if (MessageBox.Show(Resources.Resources.PresetAlreadyExistsNewNameWarningMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                    {
                        OpenWindowMessage openWindowMessage = new(typeof(AddPresetWindow));
                        OpenWindowResult result = Messenger.Send(openWindowMessage);
                        if (result.Result is true)
                        {
                            NewPresetViewmodel addVm = (NewPresetViewmodel)result.Viewmodel;
                            if (!Presets.Any(preset => preset.PresetName == addVm.NewPresetName))
                            {
                                newPreset = new(addVm.NewPresetName!, playlistData);
                                Presets.Add(newPreset);
                                Log.Debug($"Added preset {newPreset.PresetName}");
                                SaveChanges("presetAdd");
                                setActivePresetMessage = new();
                                _ = Messenger.Send(setActivePresetMessage);
                                showPresetsMessage = new();
                                _ = Messenger.Send(showPresetsMessage);
                            }
                            else
                            {
                                Log.Error($"Preset {addVm.NewPresetName} was not added: already exists");
                                _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    else
                    {
                        Log.Warning($"Preset {playlistData.PlaylistName} was not added: operation cancelled by user");
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creates a playlist from the active preset.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanCreatePlaylistFromActivePreset))]
        private void CreatePlaylistFromActivePreset()
        {
            if (!IsGameRunning)
            {
                if (IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                if (!Playlists.Any(playlist => playlist.PlaylistName == ActiveModPreset!.PresetName))
                {
                    if (ActiveModPreset!.AssociatedPlaylist is not null)
                    {
                        if (MessageBox.Show(Resources.Resources.AssociatedPlaylistAlreadyPresentWarningMessage, Resources.Resources.AssociatedPlaylistAlreadyPresentWarningTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                        {
                            Playlist newPlaylist = new(ActiveModPreset!);
                            Playlists.Add(newPlaylist);
                            Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                            SaveChanges("playlist");
                            ActiveModPreset!.AssociatedPlaylist = newPlaylist.PlaylistName;
                            SaveChanges("presetAdd");
                            Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {ActiveModPreset!.PresetName}");
                            _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            Log.Warning($"Playlist {ActiveModPreset!.PresetName} was not added: operation cancelled by user");
                        }
                    }
                    else
                    {
                        Playlist newPlaylist = new(ActiveModPreset!);
                        Playlists.Add(newPlaylist);
                        Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                        SaveChanges("playlist");
                        ActiveModPreset!.AssociatedPlaylist = newPlaylist.PlaylistName;
                        SaveChanges("presetAdd");
                        Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {ActiveModPreset!.PresetName}");
                        _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                    {
                        OpenWindowMessage openWindowMessage = new(typeof(RenamePlaylistWindow));
                        OpenWindowResult result = Messenger.Send(openWindowMessage);
                        if (result.Result is true)
                        {
                            NewPresetViewmodel addVm = (NewPresetViewmodel)result.Viewmodel;
                            if (!Playlists.Any(playlist => playlist.PlaylistName == addVm.NewPresetName))
                            {
                                if (ActiveModPreset!.AssociatedPlaylist is not null)
                                {
                                    if (MessageBox.Show(Resources.Resources.AssociatedPlaylistAlreadyPresentWarningMessage, Resources.Resources.AssociatedPlaylistAlreadyPresentWarningTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                                    {
                                        Playlist newPlaylist = new(ActiveModPreset)
                                        {
                                            PlaylistName = addVm.NewPresetName
                                        };
                                        Playlists.Add(newPlaylist);
                                        Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                        SaveChanges("playlist");
                                        ActiveModPreset!.AssociatedPlaylist = newPlaylist.PlaylistName;
                                        SaveChanges("presetAdd");
                                        Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {ActiveModPreset!.PresetName}");
                                        _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                    }
                                    else
                                    {
                                        Log.Warning($"Playlist {addVm.NewPresetName} was not added: operation cancelled by user");
                                    }
                                }
                                else
                                {
                                    Playlist newPlaylist = new(ActiveModPreset)
                                    {
                                        PlaylistName = addVm.NewPresetName
                                    };
                                    Playlists.Add(newPlaylist);
                                    Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                    SaveChanges("playlist");
                                    ActiveModPreset!.AssociatedPlaylist = newPlaylist.PlaylistName;
                                    SaveChanges("presetAdd");
                                    Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {ActiveModPreset!.PresetName}");
                                    _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                            }
                            else
                            {
                                Log.Error($"Playlist {addVm.NewPresetName} was not added: already exists");
                                _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    else
                    {
                        Log.Error($"Playlist {ActiveModPreset!.PresetName} was not added: already exists");
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Checks whether the current active mod preset is null.
        /// </summary>
        /// <returns><see langword="true"/> if the preset is not null, <see langword="false"/> otherwise.</returns>
        private bool CanCreatePlaylistFromActivePreset() => ActiveModPreset is not null;

        /// <summary>
        /// Converts a preset to a playlist.
        /// </summary>
        /// <param name="preset">Preset to be converted.</param>
        [RelayCommand]
        private void ConvertPresetToPlaylist(ModPreset preset)
        {
            if (!IsGameRunning)
            {
                if (ActiveModPreset == preset && IsPresetChanged)
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                    {
                        int index = Presets.IndexOf(ActiveModPreset!);
                        Presets.Insert(index, ActiveModPresetBackup!);
                        Presets.RemoveAt(index + 1);
                        Log.Debug("Active preset changes reverted");
                        _presetModsSaveTimer?.Stop();
                        Log.Debug("Timer stopped");
                    }
                    else
                    {
                        SaveChanges("preset");
                    }
                }
                if (!Playlists.Any(playlist => playlist.PlaylistName == preset.PresetName))
                {
                    if (preset.AssociatedPlaylist is not null)
                    {
                        if (MessageBox.Show(Resources.Resources.AssociatedPlaylistAlreadyPresentWarningMessage, Resources.Resources.AssociatedPlaylistAlreadyPresentWarningTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                        {
                            Playlist newPlaylist = new(preset);
                            Playlists.Add(newPlaylist);
                            Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                            SaveChanges("playlist");
                            preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                            SaveChanges("presetAdd");
                            Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {preset.PresetName}");
                            _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            Log.Warning($"Playlist {preset.PresetName} was not added: operation cancelled by user");
                        }
                    }
                    else
                    {
                        Playlist newPlaylist = new(preset);
                        Playlists.Add(newPlaylist);
                        Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                        SaveChanges("playlist");
                        preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                        SaveChanges("presetAdd");
                        Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {preset.PresetName}");
                        _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    if (MessageBox.Show(Resources.Resources.PlaylistAlreadyExistsWarningMessage, Resources.Resources.PlaylistAlreadyExistsErrorMessageCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) is MessageBoxResult.OK)
                    {
                        OpenWindowMessage openWindowMessage = new(typeof(RenamePlaylistWindow));
                        OpenWindowResult result = Messenger.Send(openWindowMessage);
                        if (result.Result is true)
                        {
                            NewPresetViewmodel addVm = (NewPresetViewmodel)result.Viewmodel;
                            if (!Playlists.Any(playlist => playlist.PlaylistName == addVm.NewPresetName))
                            {
                                if (preset.AssociatedPlaylist is not null)
                                {
                                    if (MessageBox.Show(Resources.Resources.AssociatedPlaylistAlreadyPresentWarningMessage, Resources.Resources.AssociatedPlaylistAlreadyPresentWarningTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                                    {
                                        Playlist newPlaylist = new(preset)
                                        {
                                            PlaylistName = addVm.NewPresetName
                                        };
                                        Playlists.Add(newPlaylist);
                                        Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                        SaveChanges("playlist");
                                        preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                        SaveChanges("presetAdd");
                                        Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {preset.PresetName}");
                                        _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                    }
                                    else
                                    {
                                        Log.Warning($"Playlist {addVm.NewPresetName} was not added: operation cancelled by user");
                                    }
                                }
                                else
                                {
                                    Playlist newPlaylist = new(preset)
                                    {
                                        PlaylistName = addVm.NewPresetName
                                    };
                                    Playlists.Add(newPlaylist);
                                    Log.Debug($"Playlist {newPlaylist.PlaylistName} added");
                                    SaveChanges("playlist");
                                    preset.AssociatedPlaylist = newPlaylist.PlaylistName;
                                    SaveChanges("presetAdd");
                                    Log.Debug($"Playlist {newPlaylist.PlaylistName} associated with preset {preset.PresetName}");
                                    _ = MessageBox.Show(Resources.Resources.PresetConvertedMessageText, Resources.Resources.PresetConvertedMessageTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                            }
                            else
                            {
                                Log.Error($"Playlist {addVm.NewPresetName} was not added: already exists");
                                _ = MessageBox.Show(Resources.Resources.PresetAlreadyExistsErrorMessageBoxText, Resources.Resources.PresetAlreadyExistsErrorMessageCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    else
                    {
                        Log.Error($"Playlist {preset.PresetName} was not added: already exists");
                    }
                }
            }
            else
            {
                _ = MessageBox.Show(Resources.Resources.GameRunningWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        #endregion
        /// <summary>
        /// Handles final actions before application close.
        /// </summary>
        [RelayCommand]
        private void Closing()
        {
            if (IsPresetChanged)
            {
                if (_appSettings!.PresetModsSaveSettings.SaveOnClosing)
                {
                    SaveChanges("preset");
                }
                else
                {
                    if (MessageBox.Show(Resources.Resources.PresetModifiedWarningMessageBoxText, Resources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                    {
                        SaveChanges("preset");
                    }
                }
            }
            if (IsChanged)
            {
                if (_appSettings!.ActiveModsSaveSettings.SaveOnClosing)
                {
                    SaveChanges("activeMods");
                }
                else
                {
                    if (MessageBox.Show(Resources.Resources.ActiveModsModifiedWarningMessageBoxMessage, Resources.Resources.ActiveModsModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.Yes)
                    {
                        SaveChanges("activeMods");
                    }
                }
            }
        }

        public void Dispose()
        {
            ((IDisposable)Log.Logger).Dispose();
            _wmiSubscription?.Dispose();
            _wmiSession?.Close();
        }
    }
}