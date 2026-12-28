using SinsIIModListManager.AppSettings;
using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Globalization;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Converter for the save on events setting.
    /// </summary>
    [ValueConversion(typeof(Settings.SaveEvents), typeof(bool))]
    public class SaveOnEventsSettingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Settings.SaveEvents events = (Settings.SaveEvents)value;
            return (string)parameter switch
            {
                "activeMoveMod" or "presetMoveMod" => events.HasFlag(Settings.SaveEvents.MoveMod),
                "activeAddMod" or "presetAddMod" => events.HasFlag(Settings.SaveEvents.AddMod),
                "activeRemoveMod" or "presetRemoveMod" => events.HasFlag(Settings.SaveEvents.RemoveMod),
                _ => false
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GetViewmodelInstanceMessage message = new(typeof(SettingsViewmodel));
            SettingsViewmodel vm = (SettingsViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(message);
            string source = (string)parameter;
            Settings.SaveEvents originalValue;
            if (source.StartsWith("active"))
            {
                originalValue = vm.ActiveModsSaveSettings.SaveOnEvents;
            }
            else
            {
                originalValue = vm.PresetModsSaveSettings.SaveOnEvents;
            }
            bool enabled = (bool)value;
            switch (source)
            {
                case "activeAddMod":
                case "presetAddMod":
                    if (!enabled)
                    {
                        return originalValue & ~Settings.SaveEvents.AddMod;
                    }
                    else
                    {
                        return originalValue | Settings.SaveEvents.AddMod;
                    }
                case "activeMoveMod":
                case "presetMoveMod":
                    if (!enabled)
                    {
                        return originalValue & ~Settings.SaveEvents.MoveMod;
                    }
                    else
                    {
                        return originalValue | Settings.SaveEvents.MoveMod;
                    }
                case "activeRemoveMod":
                case "presetRemoveMod":
                    if (!enabled)
                    {
                        return originalValue & ~Settings.SaveEvents.RemoveMod;
                    }
                    else
                    {
                        return originalValue | Settings.SaveEvents.RemoveMod;
                    }
                default:
                    return originalValue;
            }
        }
    }
}