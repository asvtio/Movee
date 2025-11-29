using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;


namespace MovieOption.Converters
{
    public class RatingToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double rating)
            {
                if (rating >= 8.0)
                    return new SolidColorBrush(Color.FromRgb(39, 174, 96));   
                else if (rating >= 6.0)
                    return new SolidColorBrush(Color.FromRgb(241, 196, 15)); 
                else if (rating >= 4.0)
                    return new SolidColorBrush(Color.FromRgb(230, 126, 34));  
                else
                    return new SolidColorBrush(Color.FromRgb(231, 76, 60));   
            }
            return new SolidColorBrush(Color.FromRgb(149, 165, 166)); 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
