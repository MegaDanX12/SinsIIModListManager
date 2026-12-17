using System.Globalization;
using System.Windows.Data;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Adds an identifier string to the searched value so it is known where to search.
    /// </summary>
    [ValueConversion(typeof(string), typeof(string))]
    public class SearchTextAppendConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string identifier = (string)parameter;
            return ((string)value) + "_" + identifier;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}