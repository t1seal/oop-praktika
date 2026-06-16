using System.Globalization;
using System.Windows.Data;
using oopPraktika.Helpers;
using oopPraktika.Models;

namespace oopPraktika.Converters;

public class ExerciseTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return "Всі типи";
        if (value is ExerciseType type)
            return ExerciseTypeHelper.ToUkrainian(type);
        return value.ToString() ?? string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
