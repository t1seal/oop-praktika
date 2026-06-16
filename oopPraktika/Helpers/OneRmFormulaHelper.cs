using oopPraktika.Models;

namespace oopPraktika.Helpers;

public static class OneRmFormulaHelper
{
    public static string ToUkrainian(OneRmFormula formula) => formula switch
    {
        OneRmFormula.Epley => "Еплі",
        OneRmFormula.Brzycki => "Бжицькі",
        _ => formula.ToString()
    };
}
