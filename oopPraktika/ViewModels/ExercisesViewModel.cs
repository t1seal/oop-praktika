using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Helpers;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class ExercisesViewModel : ObservableObject
{
    private readonly ExerciseService _exerciseService;

    [ObservableProperty] private ObservableCollection<Exercise> _exercises = new();
    [ObservableProperty] private Exercise? _selectedExercise;
    [ObservableProperty] private ExerciseType? _filterType;
    [ObservableProperty] private string _filterMuscleGroup = string.Empty;
    [ObservableProperty] private ObservableCollection<string> _muscleGroups = new();

    [ObservableProperty] private string _editName = string.Empty;
    [ObservableProperty] private ExerciseType _editType = ExerciseType.Strength;
    [ObservableProperty] private string _editMuscleGroup = string.Empty;
    [ObservableProperty] private int _editDifficulty = 1;
    [ObservableProperty] private string _editDescription = string.Empty;
    [ObservableProperty] private string _editVideoUrl = string.Empty;

    public ExerciseType[] ExerciseTypes => ExerciseTypeHelper.AllTypes;
    public ExerciseType?[] FilterTypeOptions { get; } = new ExerciseType?[] { null }
        .Concat(ExerciseTypeHelper.AllTypes.Cast<ExerciseType?>()).ToArray();

    public ExercisesViewModel(ExerciseService exerciseService)
    {
        _exerciseService = exerciseService;
        LoadMuscleGroups();
        LoadExercises();
    }

    partial void OnSelectedExerciseChanged(Exercise? value)
    {
        if (value == null) return;
        EditName = value.Name;
        EditType = value.Type;
        EditMuscleGroup = value.MuscleGroup;
        EditDifficulty = value.Difficulty;
        EditDescription = value.Description;
        EditVideoUrl = value.VideoUrl ?? string.Empty;
    }

    [RelayCommand]
    private void LoadExercises()
    {
        var list = _exerciseService.GetAll(FilterType, string.IsNullOrWhiteSpace(FilterMuscleGroup) ? null : FilterMuscleGroup);
        Exercises = new ObservableCollection<Exercise>(list);
    }

    [RelayCommand]
    private void LoadMuscleGroups()
    {
        MuscleGroups = new ObservableCollection<string>(_exerciseService.GetMuscleGroups());
    }

    [RelayCommand]
    private void NewExercise()
    {
        SelectedExercise = null;
        EditName = string.Empty;
        EditType = ExerciseType.Strength;
        EditMuscleGroup = string.Empty;
        EditDifficulty = 1;
        EditDescription = string.Empty;
        EditVideoUrl = string.Empty;
    }

    [RelayCommand]
    private void SaveExercise()
    {
        if (string.IsNullOrWhiteSpace(EditName))
            return;

        if (SelectedExercise == null)
        {
            _exerciseService.Add(new Exercise
            {
                Name = EditName,
                Type = EditType,
                MuscleGroup = EditMuscleGroup,
                Difficulty = EditDifficulty,
                Description = EditDescription,
                VideoUrl = string.IsNullOrWhiteSpace(EditVideoUrl) ? null : EditVideoUrl
            });
        }
        else
        {
            SelectedExercise.Name = EditName;
            SelectedExercise.Type = EditType;
            SelectedExercise.MuscleGroup = EditMuscleGroup;
            SelectedExercise.Difficulty = EditDifficulty;
            SelectedExercise.Description = EditDescription;
            SelectedExercise.VideoUrl = string.IsNullOrWhiteSpace(EditVideoUrl) ? null : EditVideoUrl;
            _exerciseService.Update(SelectedExercise);
        }

        LoadMuscleGroups();
        LoadExercises();
    }

    [RelayCommand]
    private void DeleteExercise()
    {
        if (SelectedExercise == null) return;
        if (_exerciseService.IsUsedInWorkoutsOrTemplates(SelectedExercise.Id))
        {
            MessageBox.Show(
                "Неможливо видалити вправу: вона використовується в тренуваннях або шаблонах.",
                "Видалення вправи",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }
        _exerciseService.Delete(SelectedExercise.Id);
        NewExercise();
        LoadExercises();
    }

    [RelayCommand]
    private void OpenVideo()
    {
        BrowserHelper.OpenUrl(SelectedExercise?.VideoUrl ?? EditVideoUrl);
    }
}
