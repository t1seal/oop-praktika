using Microsoft.EntityFrameworkCore;
using oopPraktika.Data;
using oopPraktika.Models;

namespace oopPraktika.Services;

public class ProgressService
{
    public void AddLog(ProgressLog log)
    {
        using var context = new AppDbContext();
        context.ProgressLogs.Add(log);
        context.SaveChanges();
    }

    public List<ProgressLog> GetLogsForExercise(int exerciseId)
    {
        using var context = new AppDbContext();
        return context.ProgressLogs
            .Include(pl => pl.WorkoutExercise)
                .ThenInclude(we => we.Exercise)
            .Include(pl => pl.WorkoutExercise)
                .ThenInclude(we => we.Workout)
            .Where(pl => pl.WorkoutExercise.ExerciseId == exerciseId)
            .OrderBy(pl => pl.LoggedAt)
            .ToList();
    }

    public List<(DateTime Date, double Weight)> GetWeightProgress(int exerciseId)
    {
        return GetLogsForExercise(exerciseId)
            .Select(pl => (pl.LoggedAt.Date, pl.ActualWeight))
            .ToList();
    }
}
