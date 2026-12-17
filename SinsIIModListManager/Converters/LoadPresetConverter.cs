using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Converts preset values for use in WPF data binding.
    /// </summary>
    public class LoadPresetConverter : IMultiValueConverter
    {

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is null)
            {
                return false;
            }
            else
            {
                return values[1] == DependencyProperty.UnsetValue ? false : ((int)values[1]) is not 0;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}