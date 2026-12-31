using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using SinsIIModListManager.MessageResults;
using SinsIIModListManager.Messages;
using SinsIIModListManager.Models;
using SinsIIModListManager.ViewModels;
using System.Windows;
using TextResources = SinsIIModListManager.Resources;

namespace SinsIIModListManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            try
            {
                InitializeComponent();
                Loaded += MainWindow_Loaded;
            }
            catch
            {
                Close();
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            MainViewmodel viewmodel = (MainViewmodel)DataContext;
            if (viewmodel.InitializationSuccess)
            {
                Log.Debug("Initialization was successful, subscribing to messages...");
                viewmodel.Messenger.Register<MainWindow, CurrentSelectionMessage>(this, (_, message)
                => message.Reply(GetCurrentSelection(message.Source, message.Type)));
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(CurrentSelectionMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, ListScrollActionMessage>(this, (_, message)
                    => ScrollList(message.Target, message.Mod));
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(ListScrollActionMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, ResetSearchMessage>(this, (_, message)
                    => ResetSearch(message.Target));
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(ResetSearchMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, OpenWindowMessage>(this, (_, message)
                    => message.Reply(OpenWindow(message.WindowType, message.Viewmodel)));
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(OpenWindowMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, SetActivePresetMessage>(this, (_, message)
                    => SetActivePreset(message.Index));
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(SetActivePresetMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, ShowPresetsMessage>(this, (_, _) => ShowPresetsTab());
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(ShowPresetsMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, ShowActiveModsMessage>(this, (_, _) => ShowActiveMods());
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(ShowActiveModsMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                viewmodel.Messenger.Register<MainWindow, GetActiveTabMessage>(this, (_, message) => message.Reply(ModsTabControl.SelectedIndex));
                Log.Debug($"Registered {nameof(MainWindow)} as recipient of message {nameof(GetActiveTabMessage)} on the messenger {nameof(viewmodel.Messenger)} in class {nameof(MainViewmodel)}");
                Log.Debug("Messages registered");
                if (viewmodel.IsGameRunning)
                {
                    _ = MessageBox.Show(TextResources.Resources.GameRunningWarningMessageBoxText, TextResources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                Log.Fatal("Initialization failed, application will be terminated");
                Close();
            }
        }

        /// <summary>
        /// Retrieves the current selection of a list.
        /// </summary>
        /// <param name="source">Where to retrieve the selection.</param>
        /// <param name="type">Type of value to return.</param>
        /// <returns>An instance of <see cref="CurrentSelectionResult"/> with the requested data.</returns>
        private CurrentSelectionResult GetCurrentSelection(Utils.Source source, Utils.SelectionDataType type)
        {
            if (source is Utils.Source.Preset)
            {
                if (type is Utils.SelectionDataType.ItemsList)
                {
                    List<ModData> selection = [];
                    foreach (ModData mod in ModPresetListView.SelectedItems)
                    {
                        selection.Add(mod);
                    }
                    Log.Information("Retrieved list of selected items in active preset list");
                    return new(ModPresetListView.SelectedIndex, ModPresetListView.Items.Count, selection);
                }
                else
                {
                    Log.Information("Retrieved count of selected items in active preset list");
                    return new(ModPresetListView.SelectedIndex, ModPresetListView.Items.Count);
                }
            }
            else if (source is Utils.Source.Active)
            {
                if (type is Utils.SelectionDataType.ItemsList)
                {
                    List<ModData> selection = [];
                    foreach (ModData mod in ActiveModsListView.SelectedItems)
                    {
                        selection.Add(mod);
                    }
                    Log.Information("Retrieved list of selected items in active mods list");
                    return new(ActiveModsListView.SelectedIndex, ActiveModsListView.Items.Count, selection);
                }
                else
                {
                    Log.Information("Retrieved count of selected items in active mods list");
                    return new(ActiveModsListView.SelectedIndex, ActiveModsListView.Items.Count);
                }
            }
            else
            {
                if (type is Utils.SelectionDataType.ItemsList)
                {
                    List<ModData> selection = [];
                    foreach (ModData mod in AvailableModsListView.SelectedItems)
                    {
                        selection.Add(mod);
                    }
                    Log.Information("Retrieved list of selected items in available mods list");
                    return new(AvailableModsListView.SelectedIndex, AvailableModsListView.Items.Count, selection);
                }
                else
                {
                    Log.Information("Retrieved count of selected items in available mods list");
                    return new(AvailableModsListView.SelectedIndex, AvailableModsListView.Items.Count);
                }
            }
        }

        /// <summary>
        /// Scrolls a list.
        /// </summary>
        /// <param name="target">List to scroll.</param>
        /// <param name="mod">Mod to focus on.</param>
        private void ScrollList(Utils.MoveTarget target, ModData mod)
        {
            if (target is Utils.MoveTarget.Preset)
            {
                ModPresetListView.ScrollIntoView(mod);
                Log.Information("Preset mods list scrolled");
            }
            else
            {
                ActiveModsListView.ScrollIntoView(mod);
                Log.Information("Active mods list scrolled");
            }
        }

        /// <summary>
        /// Resets the text in a search textbox.
        /// </summary>
        /// <param name="target">Textbox to reset.</param>
        private void ResetSearch(Utils.Source target)
        {
            switch (target)
            {
                case Utils.Source.Active:
                    ActiveModsSearchTextbox.Text = string.Empty;
                    Log.Information("Active mods search reset");
                    break;
                case Utils.Source.Preset:
                    PresetModsSearchTextbox.Text = string.Empty;
                    Log.Information("Preset mods search reset");
                    break;
            }
        }

        /// <summary>
        /// Opens a window.
        /// </summary>
        /// <param name="windowType">Type of window to open.</param>
        /// <param name="viewmodel">Viewmodel instance.</param>
        /// <returns>Instance of <see cref="OpenWindowResult"/> that contains the message result.</returns>
        private OpenWindowResult OpenWindow(Type windowType, object? viewmodel)
        {
            Window window = (Window)Activator.CreateInstance(windowType)!;
            window.Owner = this;
            if (viewmodel is not null)
            {
                window.DataContext = viewmodel;
            }
            bool? result = window.ShowDialog();
            ViewmodelBase vm = (window.DataContext as ViewmodelBase)!;
            vm.Messenger.UnregisterAll(window);
            return new(result, window.DataContext);
        }

        /// <summary>
        /// Sets the active mod preset.
        /// </summary>
        /// <param name="index">Index to select.</param>
        private void SetActivePreset(int index)
        {
            PresetsCombobox.SelectedIndex = index is -1 ? PresetsCombobox.Items.Count - 1 : index;
            Log.Debug($"Active preset index set to {index}");
            Log.Information("Active preset changed");
        }

        /// <summary>
        /// Displays the presets tab.
        /// </summary>
        private void ShowPresetsTab()
        {
            ModsTabControl.SelectedIndex = 1;
            Log.Information("Presets shown");
        }

        /// <summary>
        /// Displays the active mods tab.
        /// </summary>
        private void ShowActiveMods()
        {
            ModsTabControl.SelectedIndex = 0;
            Log.Information("Active mods shown");
        }

        private void PresetsCombobox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            MainViewmodel vm = (MainViewmodel)DataContext;
            if (vm.IsPresetChanged)
            {
                if (MessageBox.Show(TextResources.Resources.PresetModifiedWarningMessageBoxText, TextResources.Resources.PresetModifiedWarningMessageBoxTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) is MessageBoxResult.No)
                {
                    int index = vm.Presets.IndexOf(vm.ActiveModPreset!);
                    vm.Presets.Insert(index, vm.ActiveModPresetBackup!);
                    vm.Presets.RemoveAt(index + 1);
                    Log.Debug("Active preset changes reverted");
                }
                else
                {
                    vm.SaveChangesCommand.Execute("preset");
                }
            }
            if (PresetModsSearchTextbox is not null && !string.IsNullOrWhiteSpace(PresetModsSearchTextbox.Text))
            {
                PresetModsSearchTextbox.Text = string.Empty;
                Log.Information("Preset mods search reset");
                vm.ActiveModPreset!.PresetModSearching = false;
                vm.ActiveModPreset!.PresetModsSearch = [with(vm.ActiveModPreset!.PresetMods)];
            }
            if (vm.Presets.Count > 0)
            {
                vm.ActiveModPreset = PresetsCombobox.SelectedItem is not null ? (ModPreset)PresetsCombobox.SelectedItem : (ModPreset)PresetsCombobox.Items[^1];
                vm.ActiveModPresetBackup = PresetsCombobox.SelectedItem is not null ? new((ModPreset)PresetsCombobox.SelectedItem) : new((ModPreset)PresetsCombobox.Items[^1]);
                Log.Information("Active mod preset changed");
            }
            vm.IsPresetChanged = false;
        }
    }
}