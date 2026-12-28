using System.Globalization;
using System.Windows.Data;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Converter for save after setting.
    /// </summary>
    /// <remarks>This converts an explicit minutes value to a SelectedIndex value for a combobox.</remarks>
    [ValueConversion(typeof(int), typeof(int))]
    public class SaveAfterSettingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value switch
            {
                1 => 1,
                2 => 2,
                3 => 3,
                5 => 4,
                10 => 5,
                _ => 0
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value switch
            {
                1 => 1,
                2 => 2,
                3 => 3,
                4 => 5,
                5 => 10,
                _ => 0
            };
        }
    }
}