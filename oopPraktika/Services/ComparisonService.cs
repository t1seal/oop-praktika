using Microsoft.EntityFrameworkCore;
using oopPraktika.Data;

namespace oopPraktika.Services;

public class WorkoutComparisonResult
{
    public string WorkoutName { get; set; } = string.Empty;
    public int ExerciseCount { get; set; }
    public double TotalTonnage { get; set; }
    public double AverageWeight { get; set; }
    public int CompletedLogs { get; set; }
    public double EffectivenessScore { get; set; }
}

public class ComparisonService
{
    public WorkoutComparisonResult AnalyzeWorkout(int workoutId)
    {
        using var context = new AppDbContext();
        var workout = context.Workouts
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.ProgressLogs)
            .FirstOrDefault(w => w.Id == workoutId);

        if (workout == null)
            return new WorkoutComparisonResult();

        var logs = workout.WorkoutExercises.SelectMany(we => we.ProgressLogs).ToList();
        var tonnage = logs.Sum(l => l.ActualSets * l.ActualReps * l.ActualWeight);
        var avgWeight = logs.Count > 0 ? logs.Average(l => l.ActualWeight) : 0;

        // Простий показник ефективності: тоннаж + кількість логів + середня вага
        var score = tonnage * 0.001 + logs.Count * 10 + avgWeight;

        return new WorkoutComparisonResult
        {
            WorkoutName = workout.Name,
            ExerciseCount = workout.WorkoutExercises.Count,
            TotalTonnage = tonnage,
            AverageWeight = avgWeight,
            CompletedLogs = logs.Count,
            EffectivenessScore = Math.Round(score, 2)
        };
    }

    public (WorkoutComparisonResult First, WorkoutComparisonResult Second, string Winner) Compare(int workoutId1, int workoutId2)
    {
        var first = AnalyzeWorkout(workoutId1);
        var second = AnalyzeWorkout(workoutId2);

        string winner;
        if (first.EffectivenessScore > second.EffectivenessScore)
            winner = first.WorkoutName;
        else if (second.EffectivenessScore > first.EffectivenessScore)
            winner = second.WorkoutName;
        else
            winner = "Нічия";

        return (first, second, winner);
    }
}
