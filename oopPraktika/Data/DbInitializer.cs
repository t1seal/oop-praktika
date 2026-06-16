using oopPraktika.Models;

namespace oopPraktika.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Exercises.Any())
            return;

        var exercises = new List<Exercise>
        {
            new() { Name = "Присідання зі штангою", Type = ExerciseType.Strength, MuscleGroup = "Ноги", Difficulty = 4,
                Description = "Базова вправа для ніг та ягодиць.", VideoUrl = "https://www.youtube.com/watch?v=ultWZbUMPL8" },
            new() { Name = "Жим лежачи", Type = ExerciseType.Strength, MuscleGroup = "Груди", Difficulty = 3,
                Description = "Класичний жим для грудних м'язів.", VideoUrl = "https://www.youtube.com/watch?v=rT7DgCr-3pg" },
            new() { Name = "Станова тяга", Type = ExerciseType.Strength, MuscleGroup = "Спина", Difficulty = 5,
                Description = "Комплексна вправа для всієї задньої ланки.", VideoUrl = "https://www.youtube.com/watch?v=op9kVnSso6Q" },
            new() { Name = "Підтягування", Type = ExerciseType.Strength, MuscleGroup = "Спина", Difficulty = 4,
                Description = "Вправа з власною вагою для широчайших.", VideoUrl = "https://www.youtube.com/watch?v=eGo4IYlbE5g" },
            new() { Name = "Біг на доріжці", Type = ExerciseType.Cardio, MuscleGroup = "Кардіо", Difficulty = 2,
                Description = "Аеробне тренування на біговій доріжці.", VideoUrl = "https://www.youtube.com/watch?v=H1FJrI9gbsU" },
            new() { Name = "Стрибки на скакалці", Type = ExerciseType.Cardio, MuscleGroup = "Кардіо", Difficulty = 2,
                Description = "Інтенсивне кардіо для витривалості." },
            new() { Name = "Розтяжка хамстрінгів", Type = ExerciseType.Flexibility, MuscleGroup = "Ноги", Difficulty = 1,
                Description = "Розтяжка задньої поверхні стегна." },
            new() { Name = "Йога — поза собаки", Type = ExerciseType.Flexibility, MuscleGroup = "Все тіло", Difficulty = 2,
                Description = "Базова поза для гнучкості спини та ніг." },
            new() { Name = "Віджимання", Type = ExerciseType.Strength, MuscleGroup = "Груди", Difficulty = 2,
                Description = "Вправа з власною вагою для верху тіла." },
            new() { Name = "Планка", Type = ExerciseType.Strength, MuscleGroup = "Прес", Difficulty = 2,
                Description = "Статична вправа для м'язів кора." }
        };

        context.Exercises.AddRange(exercises);
        context.SaveChanges();

        var template = new WorkoutTemplate
        {
            Name = "Силовий базовий",
            Description = "Класичне силове тренування з базовими вправами"
        };
        context.WorkoutTemplates.Add(template);
        context.SaveChanges();

        context.WorkoutTemplateExercises.AddRange(
            new WorkoutTemplateExercise { TemplateId = template.Id, ExerciseId = exercises[0].Id, Sets = 4, Reps = 8, Weight = 60, OrderIndex = 0 },
            new WorkoutTemplateExercise { TemplateId = template.Id, ExerciseId = exercises[1].Id, Sets = 3, Reps = 10, Weight = 50, OrderIndex = 1 },
            new WorkoutTemplateExercise { TemplateId = template.Id, ExerciseId = exercises[2].Id, Sets = 3, Reps = 6, Weight = 80, OrderIndex = 2 }
        );

        var workout1 = new Workout
        {
            Name = "Силове — верх тіла",
            Date = DateTime.Today.AddDays(-3),
            Duration = 60,
            Notes = "Фокус на груди та спину",
            IsCompleted = true
        };
        context.Workouts.Add(workout1);
        context.SaveChanges();

        var we1 = new WorkoutExercise { WorkoutId = workout1.Id, ExerciseId = exercises[1].Id, Sets = 3, Reps = 10, Weight = 55, OrderIndex = 0 };
        var we2 = new WorkoutExercise { WorkoutId = workout1.Id, ExerciseId = exercises[3].Id, Sets = 4, Reps = 8, Weight = 0, OrderIndex = 1 };
        context.WorkoutExercises.AddRange(we1, we2);
        context.SaveChanges();

        context.ProgressLogs.AddRange(
            new ProgressLog { WorkoutExerciseId = we1.Id, ActualSets = 3, ActualReps = 10, ActualWeight = 55, LoggedAt = workout1.Date },
            new ProgressLog { WorkoutExerciseId = we2.Id, ActualSets = 4, ActualReps = 7, ActualWeight = 0, LoggedAt = workout1.Date }
        );

        var workout2 = new Workout
        {
            Name = "Силове — ноги",
            Date = DateTime.Today.AddDays(-1),
            Duration = 50,
            IsCompleted = true
        };
        context.Workouts.Add(workout2);
        context.SaveChanges();

        var we3 = new WorkoutExercise { WorkoutId = workout2.Id, ExerciseId = exercises[0].Id, Sets = 4, Reps = 8, Weight = 65, OrderIndex = 0 };
        context.WorkoutExercises.Add(we3);
        context.SaveChanges();

        context.ProgressLogs.Add(
            new ProgressLog { WorkoutExerciseId = we3.Id, ActualSets = 4, ActualReps = 8, ActualWeight = 65, LoggedAt = workout2.Date }
        );

        var workout3 = new Workout
        {
            Name = "Кардіо + розтяжка",
            Date = DateTime.Today,
            Duration = 40,
            IsCompleted = false
        };
        context.Workouts.Add(workout3);
        context.SaveChanges();

        context.WorkoutExercises.AddRange(
            new WorkoutExercise { WorkoutId = workout3.Id, ExerciseId = exercises[4].Id, Sets = 1, Reps = 20, Weight = 0, OrderIndex = 0 },
            new WorkoutExercise { WorkoutId = workout3.Id, ExerciseId = exercises[6].Id, Sets = 2, Reps = 15, Weight = 0, OrderIndex = 1 }
        );

        context.SaveChanges();
    }
}
