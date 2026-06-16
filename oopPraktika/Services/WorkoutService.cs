using Microsoft.EntityFrameworkCore;
using oopPraktika.Data;
using oopPraktika.Models;

namespace oopPraktika.Services;

public class WorkoutService
{
    public List<Workout> GetList(bool onlyIncomplete = false)
    {
        using var context = new AppDbContext();
        var query = context.Workouts.AsNoTracking().AsQueryable();

        if (onlyIncomplete)
            query = query.Where(w => !w.IsCompleted);

        return query.OrderByDescending(w => w.Date).ToList();
    }

    public List<Workout> GetAll(DateTime? from = null, DateTime? to = null, ExerciseType? exerciseType = null, string? search = null)
    {
        using var context = new AppDbContext();
        var query = context.Workouts
            .AsNoTracking()
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
            .AsQueryable();

        if (from.HasValue)
            query = query.Where(w => w.Date >= from.Value.Date);

        if (to.HasValue)
            query = query.Where(w => w.Date <= to.Value.Date);

        if (exerciseType.HasValue)
            query = query.Where(w => w.WorkoutExercises.Any(we => we.Exercise.Type == exerciseType.Value));

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(w => w.Name.Contains(search) || (w.Notes != null && w.Notes.Contains(search)));

        return query.OrderByDescending(w => w.Date).ToList();
    }

    public Workout? GetById(int id)
    {
        using var context = new AppDbContext();
        return context.Workouts
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.ProgressLogs)
            .FirstOrDefault(w => w.Id == id);
    }

    public Workout Create(Workout workout)
    {
        using var context = new AppDbContext();
        context.Workouts.Add(workout);
        context.SaveChanges();
        return workout;
    }

    public void Update(Workout workout)
    {
        using var context = new AppDbContext();
        var entity = context.Workouts.Find(workout.Id);
        if (entity == null) return;

        entity.Name = workout.Name;
        entity.Date = workout.Date;
        entity.Duration = workout.Duration;
        entity.Notes = workout.Notes;
        entity.IsCompleted = workout.IsCompleted;
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        using var context = new AppDbContext();
        var workout = context.Workouts.Find(id);
        if (workout != null)
        {
            context.Workouts.Remove(workout);
            context.SaveChanges();
        }
    }

    public void SaveWorkoutExercises(int workoutId, List<WorkoutExercise> exercises)
    {
        using var context = new AppDbContext();
        var existing = context.WorkoutExercises
            .Include(we => we.ProgressLogs)
            .Where(we => we.WorkoutId == workoutId)
            .ToList();

        var savedLogs = existing
            .SelectMany(we => we.ProgressLogs.Select(pl => new
            {
                we.ExerciseId,
                pl.ActualSets,
                pl.ActualReps,
                pl.ActualWeight,
                pl.Notes,
                pl.LoggedAt
            }))
            .ToList();

        context.WorkoutExercises.RemoveRange(existing);

        var newRows = exercises.Select((e, i) => new WorkoutExercise
        {
            WorkoutId = workoutId,
            ExerciseId = e.ExerciseId,
            Sets = e.Sets,
            Reps = e.Reps,
            Weight = e.Weight,
            OrderIndex = i
        }).ToList();

        context.WorkoutExercises.AddRange(newRows);
        context.SaveChanges();

        foreach (var row in newRows)
        {
            foreach (var log in savedLogs.Where(l => l.ExerciseId == row.ExerciseId))
            {
                context.ProgressLogs.Add(new ProgressLog
                {
                    WorkoutExerciseId = row.Id,
                    ActualSets = log.ActualSets,
                    ActualReps = log.ActualReps,
                    ActualWeight = log.ActualWeight,
                    Notes = log.Notes,
                    LoggedAt = log.LoggedAt
                });
            }
        }

        if (savedLogs.Count > 0)
            context.SaveChanges();
    }

    public List<WorkoutExercise> GetWorkoutExercises(int workoutId)
    {
        using var context = new AppDbContext();
        return context.WorkoutExercises
            .AsNoTracking()
            .Include(we => we.Exercise)
            .Where(we => we.WorkoutId == workoutId)
            .OrderBy(we => we.OrderIndex)
            .ToList();
    }

    public List<DateTime> GetWorkoutDatesInMonth(int year, int month)
    {
        using var context = new AppDbContext();
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);
        return context.Workouts
            .Where(w => w.Date >= start && w.Date < end)
            .Select(w => w.Date.Date)
            .Distinct()
            .ToList();
    }
}
