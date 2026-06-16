using Microsoft.EntityFrameworkCore;
using oopPraktika.Data;
using oopPraktika.Models;

namespace oopPraktika.Services;

public class TemplateService
{
    public List<WorkoutTemplate> GetAll()
    {
        using var context = new AppDbContext();
        return context.WorkoutTemplates
            .Include(t => t.Exercises)
                .ThenInclude(e => e.Exercise)
            .OrderBy(t => t.Name)
            .ToList();
    }

    public WorkoutTemplate? GetById(int id)
    {
        using var context = new AppDbContext();
        return context.WorkoutTemplates
            .Include(t => t.Exercises)
                .ThenInclude(e => e.Exercise)
            .FirstOrDefault(t => t.Id == id);
    }

    public void Add(WorkoutTemplate template)
    {
        using var context = new AppDbContext();
        context.WorkoutTemplates.Add(template);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        using var context = new AppDbContext();
        var template = context.WorkoutTemplates.Find(id);
        if (template != null)
        {
            context.WorkoutTemplates.Remove(template);
            context.SaveChanges();
        }
    }

    public Workout CreateWorkoutFromTemplate(int templateId, string name, DateTime date)
    {
        using var context = new AppDbContext();
        var template = context.WorkoutTemplates
            .Include(t => t.Exercises)
            .FirstOrDefault(t => t.Id == templateId);

        if (template == null)
            throw new InvalidOperationException("Шаблон не знайдено");

        var workout = new Workout
        {
            Name = name,
            Date = date,
            Duration = 60,
            IsCompleted = false
        };
        context.Workouts.Add(workout);
        context.SaveChanges();

        var exercises = template.Exercises
            .OrderBy(e => e.OrderIndex)
            .Select((te, i) => new WorkoutExercise
            {
                WorkoutId = workout.Id,
                ExerciseId = te.ExerciseId,
                Sets = te.Sets,
                Reps = te.Reps,
                Weight = te.Weight,
                OrderIndex = i
            })
            .ToList();

        context.WorkoutExercises.AddRange(exercises);
        context.SaveChanges();

        return workout;
    }

    public WorkoutTemplate CreateTemplateFromWorkout(int workoutId, string templateName, string? description)
    {
        using var context = new AppDbContext();
        var workout = context.Workouts
            .Include(w => w.WorkoutExercises)
            .FirstOrDefault(w => w.Id == workoutId);

        if (workout == null)
            throw new InvalidOperationException("Тренування не знайдено");

        var template = new WorkoutTemplate
        {
            Name = templateName,
            Description = description
        };
        context.WorkoutTemplates.Add(template);
        context.SaveChanges();

        var templateExercises = workout.WorkoutExercises
            .OrderBy(we => we.OrderIndex)
            .Select(we => new WorkoutTemplateExercise
            {
                TemplateId = template.Id,
                ExerciseId = we.ExerciseId,
                Sets = we.Sets,
                Reps = we.Reps,
                Weight = we.Weight,
                OrderIndex = we.OrderIndex
            })
            .ToList();

        context.WorkoutTemplateExercises.AddRange(templateExercises);
        context.SaveChanges();

        return template;
    }
}
