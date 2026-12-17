using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Allows or prevents search in the active preset list.
    /// </summary>
    public class AllowPresetSearchConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is null)
            {
                return false;
            }
            else
            {
                return values[1] == DependencyProperty.UnsetValue || (int)values[1] is 0;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}