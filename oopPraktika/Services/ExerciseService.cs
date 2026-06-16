using Microsoft.EntityFrameworkCore;
using oopPraktika.Data;
using oopPraktika.Models;

namespace oopPraktika.Services;

public class ExerciseService
{
    public List<Exercise> GetAll(ExerciseType? type = null, string? muscleGroup = null)
    {
        using var context = new AppDbContext();
        var query = context.Exercises.AsQueryable();

        if (type.HasValue)
            query = query.Where(e => e.Type == type.Value);

        if (!string.IsNullOrWhiteSpace(muscleGroup))
            query = query.Where(e => e.MuscleGroup.Contains(muscleGroup));

        return query.OrderBy(e => e.Name).ToList();
    }

    public List<string> GetMuscleGroups()
    {
        using var context = new AppDbContext();
        return context.Exercises.Select(e => e.MuscleGroup).Distinct().OrderBy(g => g).ToList();
    }

    public void Add(Exercise exercise)
    {
        using var context = new AppDbContext();
        context.Exercises.Add(exercise);
        context.SaveChanges();
    }

    public void Update(Exercise exercise)
    {
        using var context = new AppDbContext();
        var entity = context.Exercises.Find(exercise.Id);
        if (entity == null) return;

        entity.Name = exercise.Name;
        entity.Type = exercise.Type;
        entity.MuscleGroup = exercise.MuscleGroup;
        entity.Difficulty = exercise.Difficulty;
        entity.Description = exercise.Description;
        entity.VideoUrl = exercise.VideoUrl;
        context.SaveChanges();
    }

    public bool IsUsedInWorkoutsOrTemplates(int id)
    {
        using var context = new AppDbContext();
        return context.WorkoutExercises.Any(we => we.ExerciseId == id)
            || context.WorkoutTemplateExercises.Any(te => te.ExerciseId == id);
    }

    public void Delete(int id)
    {
        using var context = new AppDbContext();
        var exercise = context.Exercises.Find(id);
        if (exercise != null)
        {
            context.Exercises.Remove(exercise);
            context.SaveChanges();
        }
    }
}
