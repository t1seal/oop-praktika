namespace oopPraktika.Models;

public class WorkoutExercise
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int Sets { get; set; }
    public int Reps { get; set; }
    public double Weight { get; set; }
    public int OrderIndex { get; set; }

    public ICollection<ProgressLog> ProgressLogs { get; set; } = new List<ProgressLog>();
}
