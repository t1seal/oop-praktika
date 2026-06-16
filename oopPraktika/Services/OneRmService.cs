using oopPraktika.Models;

namespace oopPraktika.Services;

public class OneRmService
{
    public double Calculate(double weight, int reps, OneRmFormula formula)
    {
        if (weight <= 0 || reps <= 0)
            return 0;

        if (reps == 1)
            return weight;

        return formula switch
        {
            OneRmFormula.Epley => weight * (1 + reps / 30.0),
            OneRmFormula.Brzycki when reps >= 37 => 0,
            OneRmFormula.Brzycki => weight * (36.0 / (37.0 - reps)),
            _ => weight
        };
    }
}
