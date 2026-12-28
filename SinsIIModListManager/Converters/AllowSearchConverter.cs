using SinsIIModListManager.Messages;
using SinsIIModListManager.ViewModels;
using System.Globalization;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager.Converters
{
    /// <summary>
    /// Allows or prevents searching depending on the count of elements in a list.
    /// </summary>
    [ValueConversion(typeof(int), typeof(bool))]
    public class AllowSearchConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GetViewmodelInstanceMessage message = new(typeof(MainViewmodel));
            MainViewmodel vm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(message);
            if (vm.IsGameRunning)
            {
                return true;
            }
            return (int)value is 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}