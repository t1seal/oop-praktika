using Microsoft.EntityFrameworkCore;
using oopPraktika.Data;

namespace oopPraktika.Services;

public class StatisticsService
{
    public double GetTotalTonnage(int year, int month)
    {
        using var context = new AppDbContext();
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);

        return context.ProgressLogs
            .Include(pl => pl.WorkoutExercise)
            .Where(pl => pl.LoggedAt >= start && pl.LoggedAt < end)
            .Sum(pl => pl.ActualSets * pl.ActualReps * pl.ActualWeight);
    }

    public int GetWorkoutCount(int year, int month)
    {
        using var context = new AppDbContext();
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);

        return context.Workouts
            .Count(w => w.Date >= start && w.Date < end);
    }

    public int GetCompletedWorkoutCount(int year, int month)
    {
        using var context = new AppDbContext();
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);

        return context.Workouts
            .Count(w => w.Date >= start && w.Date < end && w.IsCompleted);
    }
}
