using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class ConstructorViewModel : ObservableObject
{
    private readonly WorkoutService _workoutService;
    private readonly ExerciseService _exerciseService;
    private readonly TemplateService _templateService;
    private bool _isSaving;
    private bool _skipLoad;
    private bool _suppressSelectionEvents;
    private bool _isLoadingExercises;
    private int? _loadedWorkoutId;
    private int? _lastSelectedWorkoutId;

    [ObservableProperty] private ObservableCollection<Workout> _workouts = new();
    [ObservableProperty] private int? _selectedWorkoutId;
    [ObservableProperty] private ObservableCollection<Exercise> _availableExercises = new();
    [ObservableProperty] private Exercise? _selectedAvailableExercise;
    [ObservableProperty] private ObservableCollection<WorkoutExercise> _workoutExercises = new();
    [ObservableProperty] private WorkoutExercise? _selectedWorkoutExercise;

    [ObservableProperty] private int _editSets = 3;
    [ObservableProperty] private int _editReps = 10;
    [ObservableProperty] private double _editWeight;

    [ObservableProperty] private string _templateName = string.Empty;
    [ObservableProperty] private bool _isDirty;

    public event Action<int>? WorkoutExercisesSaved;

    public ConstructorViewModel(WorkoutService workoutService, ExerciseService exerciseService, TemplateService templateService)
    {
        _workoutService = workoutService;
        _exerciseService = exerciseService;
        _templateService = templateService;
        LoadWorkouts();
        LoadAvailableExercises();
    }

    public void SelectWorkout(int workoutId)
    {
        if (SelectedWorkoutId == workoutId && _loadedWorkoutId == workoutId)
            return;

        if (!Workouts.Any(w => w.Id == workoutId))
        {
            LoadWorkouts();
            if (!Workouts.Any(w => w.Id == workoutId))
                return;
        }

        _suppressSelectionEvents = true;
        try
        {
            if (SelectedWorkoutId != workoutId)
                SelectedWorkoutId = workoutId;
            _lastSelectedWorkoutId = workoutId;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        if (_loadedWorkoutId != workoutId)
            LoadWorkoutExercises();
    }

    [RelayCommand]
    private void LoadWorkouts()
    {
        var selectedId = SelectedWorkoutId;
        var fresh = _workoutService.GetList();
        var freshIds = fresh.Select(w => w.Id).ToHashSet();

        _suppressSelectionEvents = true;
        try
        {
            for (var i = Workouts.Count - 1; i >= 0; i--)
            {
                if (!freshIds.Contains(Workouts[i].Id))
                    Workouts.RemoveAt(i);
            }

            var existingIds = Workouts.Select(w => w.Id).ToHashSet();
            foreach (var workout in fresh.Where(w => !existingIds.Contains(w.Id)))
                Workouts.Add(workout);
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        if (selectedId.HasValue && freshIds.Contains(selectedId.Value))
            return;

        if (!selectedId.HasValue)
            return;

        _skipLoad = true;
        _suppressSelectionEvents = true;
        try
        {
            SelectedWorkoutId = null;
            _lastSelectedWorkoutId = null;
            _loadedWorkoutId = null;
            WorkoutExercises.Clear();
            IsDirty = false;
        }
        finally
        {
            _suppressSelectionEvents = false;
            _skipLoad = false;
        }
    }

    [RelayCommand]
    private void LoadAvailableExercises()
    {
        AvailableExercises.Clear();
        foreach (var exercise in _exerciseService.GetAll())
            AvailableExercises.Add(exercise);
    }

    partial void OnSelectedWorkoutIdChanged(int? value)
    {
        if (_suppressSelectionEvents || _skipLoad)
            return;

        if (value == _lastSelectedWorkoutId)
            return;

        _lastSelectedWorkoutId = value;

        if (value == _loadedWorkoutId)
            return;

        LoadWorkoutExercises();
    }

    [RelayCommand]
    private void LoadWorkoutExercises()
    {
        if (_isLoadingExercises)
            return;

        if (!SelectedWorkoutId.HasValue)
        {
            WorkoutExercises.Clear();
            _loadedWorkoutId = null;
            IsDirty = false;
            return;
        }

        if (_loadedWorkoutId == SelectedWorkoutId.Value)
            return;

        _isLoadingExercises = true;
        try
        {
            var workoutId = SelectedWorkoutId.Value;
            var list = _workoutService.GetWorkoutExercises(workoutId);
            WorkoutExercises.Clear();
            foreach (var item in list)
                WorkoutExercises.Add(item);
            _loadedWorkoutId = workoutId;
            IsDirty = false;
        }
        finally
        {
            _isLoadingExercises = false;
        }
    }

    [RelayCommand]
    private void AddExercise()
    {
        if (!SelectedWorkoutId.HasValue || SelectedAvailableExercise == null) return;

        var item = new WorkoutExercise
        {
            WorkoutId = SelectedWorkoutId.Value,
            ExerciseId = SelectedAvailableExercise.Id,
            Exercise = SelectedAvailableExercise,
            Sets = EditSets,
            Reps = EditReps,
            Weight = EditWeight,
            OrderIndex = WorkoutExercises.Count
        };
        WorkoutExercises.Add(item);
        IsDirty = true;
    }

    [RelayCommand]
    private void RemoveExercise()
    {
        if (SelectedWorkoutExercise == null) return;
        WorkoutExercises.Remove(SelectedWorkoutExercise);
        IsDirty = true;
    }

    [RelayCommand]
    private void MoveUp()
    {
        if (SelectedWorkoutExercise == null) return;
        var index = WorkoutExercises.IndexOf(SelectedWorkoutExercise);
        if (index <= 0) return;
        WorkoutExercises.Move(index, index - 1);
        IsDirty = true;
    }

    [RelayCommand]
    private void MoveDown()
    {
        if (SelectedWorkoutExercise == null) return;
        var index = WorkoutExercises.IndexOf(SelectedWorkoutExercise);
        if (index < 0 || index >= WorkoutExercises.Count - 1) return;
        WorkoutExercises.Move(index, index + 1);
        IsDirty = true;
    }

    [RelayCommand]
    private void UpdateSelectedParams()
    {
        if (SelectedWorkoutExercise == null) return;
        SelectedWorkoutExercise.Sets = EditSets;
        SelectedWorkoutExercise.Reps = EditReps;
        SelectedWorkoutExercise.Weight = EditWeight;
        IsDirty = true;
    }

    partial void OnSelectedWorkoutExerciseChanged(WorkoutExercise? value)
    {
        if (value == null) return;
        EditSets = value.Sets;
        EditReps = value.Reps;
        EditWeight = value.Weight;
    }

    [RelayCommand]
    private void SaveExercises()
    {
        if (!SelectedWorkoutId.HasValue || _isSaving) return;

        _isSaving = true;
        try
        {
            var workoutId = SelectedWorkoutId.Value;
            _workoutService.SaveWorkoutExercises(workoutId, WorkoutExercises.ToList());
            _loadedWorkoutId = null;
            LoadWorkoutExercises();
            WorkoutExercisesSaved?.Invoke(workoutId);
        }
        finally
        {
            _isSaving = false;
        }
    }

    [RelayCommand]
    private void SaveAsTemplate()
    {
        if (!SelectedWorkoutId.HasValue || string.IsNullOrWhiteSpace(TemplateName)) return;

        if (IsDirty)
            SaveExercises();

        _templateService.CreateTemplateFromWorkout(SelectedWorkoutId.Value, TemplateName, null);
        TemplateName = string.Empty;
    }

    public void ReorderExercises(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || toIndex < 0 || fromIndex >= WorkoutExercises.Count || toIndex >= WorkoutExercises.Count)
            return;
        WorkoutExercises.Move(fromIndex, toIndex);
        IsDirty = true;
    }
}
