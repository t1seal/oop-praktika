using oopPraktika.Models;

namespace oopPraktika.Helpers;

public static class ExerciseTypeHelper
{
    public static string ToUkrainian(ExerciseType type) => type switch
    {
        ExerciseType.Strength => "Силова",
        ExerciseType.Cardio => "Кардіо",
        ExerciseType.Flexibility => "Гнучкість",
        _ => type.ToString()
    };

    public static ExerciseType[] AllTypes { get; } = Enum.GetValues<ExerciseType>();
}
