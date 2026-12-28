using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Globalization;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager.Converters
{
    [ValueConversion(typeof(string), typeof(bool))]
    public class ButtonEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string param = (string)parameter;
            int count = (int)value;
            if (param.StartsWith("move"))
            {
                GetViewmodelInstanceMessage message = new(typeof(MainViewmodel));
                MainViewmodel vm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(message);
                if (param is "moveActive" && vm!.ActiveModsSearching)
                {
                    return false;
                }
                if (param is "movePreset" && vm!.ActiveModPreset?.PresetModSearching == true)
                {
                    return false;
                }
                if (count is 1)
                {
                    return true;
                }
                else if (count is 0 or > 1)
                {
                    return false;
                }
            }
            else
            {
                return count > 0;
            }
            return true;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}