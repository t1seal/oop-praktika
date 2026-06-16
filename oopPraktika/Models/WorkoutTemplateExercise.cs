namespace oopPraktika.Models;

public class WorkoutTemplateExercise
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public WorkoutTemplate Template { get; set; } = null!;
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int Sets { get; set; }
    public int Reps { get; set; }
    public double Weight { get; set; }
    public int OrderIndex { get; set; }
}
