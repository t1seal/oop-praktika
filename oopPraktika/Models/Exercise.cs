namespace oopPraktika.Models;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ExerciseType Type { get; set; }
    public string MuscleGroup { get; set; } = string.Empty;
    public int Difficulty { get; set; } = 1;
    public string Description { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    public ICollection<WorkoutTemplateExercise> TemplateExercises { get; set; } = new List<WorkoutTemplateExercise>();
}
