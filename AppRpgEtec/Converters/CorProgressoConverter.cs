using System.Globalization;

namespace AppRpgEtec.Converters
{
    public class CorProgressoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int pontos = (int)value;

            if (pontos == 100) return Colors.SeaGreen;
            if (pontos >= 75) return Colors.YellowGreen;
            if (pontos >= 25) return Colors.Yellow;
            if (pontos >= 1) return Colors.OrangeRed;
            return Colors.Red;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
