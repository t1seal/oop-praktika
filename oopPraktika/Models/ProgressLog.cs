namespace oopPraktika.Models;

public class ProgressLog
{
    public int Id { get; set; }
    public int WorkoutExerciseId { get; set; }
    public WorkoutExercise WorkoutExercise { get; set; } = null!;
    public int ActualSets { get; set; }
    public int ActualReps { get; set; }
    public double ActualWeight { get; set; }
    public string? Notes { get; set; }
    public DateTime LoggedAt { get; set; } = DateTime.Now;
}
