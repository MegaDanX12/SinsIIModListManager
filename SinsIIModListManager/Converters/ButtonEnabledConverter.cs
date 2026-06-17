using System.Globalization;
using System.Windows.Data;

namespace SinsIIModListManager.Converters
{
    public class ButtonEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string param = (string)parameter;
            int count = (int)value;
            if (param is "move")
            {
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