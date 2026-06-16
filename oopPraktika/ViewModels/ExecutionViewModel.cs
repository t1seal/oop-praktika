using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Helpers;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class ExecutionViewModel : ObservableObject, IDisposable
{
    private readonly WorkoutService _workoutService;
    private readonly ProgressService _progressService;
    private readonly RestTimerService _restTimer;
    private bool _suppressSelectionEvents;
    private bool _isLoadingExercises;
    private int? _loadedWorkoutId;
    private int? _lastSelectedWorkoutId;

    [ObservableProperty] private ObservableCollection<Workout> _workouts = new();
    [ObservableProperty] private int? _selectedWorkoutId;
    [ObservableProperty] private ObservableCollection<WorkoutExercise> _exercises = new();
    [ObservableProperty] private int? _currentExerciseId;
    [ObservableProperty] private WorkoutExercise? _currentExercise;
    [ObservableProperty] private int _currentSet = 1;

    [ObservableProperty] private int _actualSets = 3;
    [ObservableProperty] private int _actualReps = 10;
    [ObservableProperty] private double _actualWeight;
    [ObservableProperty] private string _logNotes = string.Empty;

    [ObservableProperty] private int _restSeconds = 60;
    [ObservableProperty] private int _timerDisplay;
    [ObservableProperty] private bool _isTimerRunning;
    [ObservableProperty] private string _timerStatus = "Готово до відпочинку";

    public ExecutionViewModel(WorkoutService workoutService, ProgressService progressService)
    {
        _workoutService = workoutService;
        _progressService = progressService;
        _restTimer = new RestTimerService();
        _restTimer.Tick += seconds => TimerDisplay = seconds;
        _restTimer.Completed += () =>
        {
            IsTimerRunning = false;
            TimerStatus = "Відпочинок завершено!";
        };
        LoadWorkouts();
    }

    [RelayCommand]
    private void LoadWorkouts()
    {
        var selectedId = SelectedWorkoutId;

        _suppressSelectionEvents = true;
        try
        {
            Workouts.Clear();
            foreach (var workout in _workoutService.GetList(onlyIncomplete: true))
                Workouts.Add(workout);
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        _suppressSelectionEvents = true;
        try
        {
            if (selectedId.HasValue && Workouts.Any(w => w.Id == selectedId.Value))
                SelectedWorkoutId = selectedId;
            else
                SelectedWorkoutId = null;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        if (SelectedWorkoutId.HasValue && _loadedWorkoutId != SelectedWorkoutId)
            ReloadExercises();
        else if (!SelectedWorkoutId.HasValue)
            ReloadExercises();
    }

    partial void OnSelectedWorkoutIdChanged(int? value)
    {
        if (_suppressSelectionEvents)
            return;

        if (value == _lastSelectedWorkoutId)
            return;

        _lastSelectedWorkoutId = value;

        if (value == _loadedWorkoutId)
            return;

        ReloadExercises();
    }

    public void RefreshExercisesIfWorkout(int workoutId)
    {
        if (SelectedWorkoutId != workoutId)
            return;

        _loadedWorkoutId = null;
        ReloadExercises(preserveCurrentExercise: true);
    }

    private void ReloadExercises(bool preserveCurrentExercise = false)
    {
        if (_isLoadingExercises)
            return;

        if (!SelectedWorkoutId.HasValue)
        {
            Exercises.Clear();
            CurrentExerciseId = null;
            _loadedWorkoutId = null;
            return;
        }

        if (_loadedWorkoutId == SelectedWorkoutId.Value)
            return;

        _isLoadingExercises = true;
        try
        {
            var workoutId = SelectedWorkoutId.Value;
            var keepId = preserveCurrentExercise ? CurrentExerciseId : null;
            var list = _workoutService.GetWorkoutExercises(workoutId);
            Exercises.Clear();
            foreach (var item in list)
                Exercises.Add(item);
            _loadedWorkoutId = workoutId;
            CurrentExerciseId = keepId.HasValue && Exercises.Any(e => e.Id == keepId.Value)
                ? keepId
                : Exercises.FirstOrDefault()?.Id;
        }
        finally
        {
            _isLoadingExercises = false;
        }
    }

    partial void OnCurrentExerciseIdChanged(int? value)
    {
        CurrentExercise = value.HasValue
            ? Exercises.FirstOrDefault(e => e.Id == value.Value)
            : null;
        CurrentSet = 1;
        ResetActualFromCurrent();
    }

    private void ResetActualFromCurrent()
    {
        if (CurrentExercise == null) return;
        ActualSets = 1;
        ActualReps = CurrentExercise.Reps;
        ActualWeight = CurrentExercise.Weight;
    }

    [RelayCommand]
    private void LogSet()
    {
        if (CurrentExercise == null) return;

        _progressService.AddLog(new ProgressLog
        {
            WorkoutExerciseId = CurrentExercise.Id,
            ActualSets = ActualSets,
            ActualReps = ActualReps,
            ActualWeight = ActualWeight,
            Notes = string.IsNullOrWhiteSpace(LogNotes) ? null : LogNotes,
            LoggedAt = DateTime.Now
        });

        LogNotes = string.Empty;

        if (CurrentSet < CurrentExercise.Sets)
        {
            CurrentSet++;
            StartRestTimer();
        }
        else
        {
            var index = Exercises.IndexOf(CurrentExercise);
            if (index < Exercises.Count - 1)
            {
                CurrentExerciseId = Exercises[index + 1].Id;
                TimerStatus = "Перехід до наступної вправи";
            }
            else
            {
                CompleteWorkout();
            }
        }
    }

    [RelayCommand]
    private void StartRestTimer()
    {
        IsTimerRunning = true;
        TimerStatus = "Відпочинок...";
        _restTimer.Start(RestSeconds);
    }

    [RelayCommand]
    private void StopRestTimer()
    {
        _restTimer.Stop();
        IsTimerRunning = false;
        TimerDisplay = 0;
        TimerStatus = "Таймер зупинено";
    }

    [RelayCommand]
    private void CompleteWorkout()
    {
        if (!SelectedWorkoutId.HasValue) return;

        var workout = Workouts.FirstOrDefault(w => w.Id == SelectedWorkoutId.Value);
        if (workout == null) return;

        workout.IsCompleted = true;
        _workoutService.Update(workout);
        TimerStatus = "Тренування завершено!";
        LoadWorkouts();
    }

    [RelayCommand]
    private void OpenVideo()
    {
        BrowserHelper.OpenUrl(CurrentExercise?.Exercise?.VideoUrl);
    }

    public void Dispose() => _restTimer.Dispose();
}
