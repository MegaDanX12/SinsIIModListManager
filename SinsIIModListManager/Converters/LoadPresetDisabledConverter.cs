using System.Globalization;
using System.Windows.Data;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Converts the state of the "Load preset" button to a string.
    /// </summary>
    [ValueConversion(typeof(bool), typeof(string))]
    public class LoadPresetDisabledConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool enabled = (bool)value;
            if (enabled)
            {
                return null;
            }
            else
            {
                return Resources.Resources.LoadPresetButtonDisabledTooltip;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}