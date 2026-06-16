using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class WorkoutsViewModel : ObservableObject
{
    private readonly WorkoutService _workoutService;
    private readonly TemplateService _templateService;

    [ObservableProperty] private ObservableCollection<Workout> _workouts = new();
    [ObservableProperty] private Workout? _selectedWorkout;
    [ObservableProperty] private DateTime? _filterFrom = DateTime.Today.AddMonths(-1);
    [ObservableProperty] private DateTime? _filterTo = DateTime.Today.AddMonths(1);
    [ObservableProperty] private ExerciseType? _filterType;
    [ObservableProperty] private string _searchText = string.Empty;

    [ObservableProperty] private string _newWorkoutName = "Нове тренування";
    [ObservableProperty] private DateTime _newWorkoutDate = DateTime.Today;
    [ObservableProperty] private ObservableCollection<WorkoutTemplate> _templates = new();
    [ObservableProperty] private WorkoutTemplate? _selectedTemplate;

    [ObservableProperty] private string _editName = string.Empty;
    [ObservableProperty] private DateTime _editDate = DateTime.Today;
    [ObservableProperty] private int _editDuration = 60;
    [ObservableProperty] private string _editNotes = string.Empty;

    public event Action<int>? WorkoutSelectedForEdit;

    public ExerciseType?[] FilterTypeOptions { get; } = new ExerciseType?[] { null }
        .Concat(Helpers.ExerciseTypeHelper.AllTypes.Cast<ExerciseType?>()).ToArray();

    public WorkoutsViewModel(WorkoutService workoutService, TemplateService templateService)
    {
        _workoutService = workoutService;
        _templateService = templateService;
        LoadWorkouts();
        LoadTemplates();
    }

    [RelayCommand]
    public void LoadWorkouts()
    {
        var selectedId = SelectedWorkout?.Id;
        var list = _workoutService.GetAll(FilterFrom, FilterTo, FilterType,
            string.IsNullOrWhiteSpace(SearchText) ? null : SearchText);

        Workouts.Clear();
        foreach (var workout in list)
            Workouts.Add(workout);

        if (selectedId.HasValue)
            SelectedWorkout = Workouts.FirstOrDefault(w => w.Id == selectedId.Value);
    }

    [RelayCommand]
    private void LoadTemplates()
    {
        Templates = new ObservableCollection<WorkoutTemplate>(_templateService.GetAll());
    }

    [RelayCommand]
    private void CreateWorkout()
    {
        var workout = _workoutService.Create(new Workout
        {
            Name = NewWorkoutName,
            Date = NewWorkoutDate,
            Duration = 60,
            IsCompleted = false
        });
        LoadWorkouts();
        SelectedWorkout = Workouts.FirstOrDefault(w => w.Id == workout.Id);
    }

    [RelayCommand]
    private void CreateFromTemplate()
    {
        if (SelectedTemplate == null) return;
        var workout = _templateService.CreateWorkoutFromTemplate(
            SelectedTemplate.Id, $"{SelectedTemplate.Name} ({NewWorkoutDate:dd.MM.yyyy})", NewWorkoutDate);
        LoadWorkouts();
        SelectedWorkout = Workouts.FirstOrDefault(w => w.Id == workout.Id);
    }

    [RelayCommand]
    private void DeleteWorkout()
    {
        if (SelectedWorkout == null) return;
        _workoutService.Delete(SelectedWorkout.Id);
        SelectedWorkout = null;
        LoadWorkouts();
    }

    [RelayCommand]
    private void EditWorkout()
    {
        if (SelectedWorkout == null) return;
        WorkoutSelectedForEdit?.Invoke(SelectedWorkout.Id);
    }

    partial void OnSelectedWorkoutChanged(Workout? value)
    {
        if (value == null)
        {
            EditName = string.Empty;
            EditDate = DateTime.Today;
            EditDuration = 60;
            EditNotes = string.Empty;
            return;
        }

        EditName = value.Name;
        EditDate = value.Date;
        EditDuration = value.Duration;
        EditNotes = value.Notes ?? string.Empty;
    }

    [RelayCommand]
    private void SaveWorkoutMetadata()
    {
        if (SelectedWorkout == null) return;

        var id = SelectedWorkout.Id;
        SelectedWorkout.Name = EditName;
        SelectedWorkout.Date = EditDate;
        SelectedWorkout.Duration = EditDuration;
        SelectedWorkout.Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes;
        _workoutService.Update(SelectedWorkout);
        LoadWorkouts();
        SelectedWorkout = Workouts.FirstOrDefault(w => w.Id == id);
    }
}
