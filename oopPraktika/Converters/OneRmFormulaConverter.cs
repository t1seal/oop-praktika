using System.Globalization;
using System.Windows.Data;
using oopPraktika.Helpers;
using oopPraktika.Models;

namespace oopPraktika.Converters;

public class OneRmFormulaConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is OneRmFormula formula)
            return OneRmFormulaHelper.ToUkrainian(formula);
        return value?.ToString() ?? string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
