using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class ComparisonViewModel : ObservableObject
{
    private readonly WorkoutService _workoutService;
    private readonly ComparisonService _comparisonService;

    [ObservableProperty] private ObservableCollection<Workout> _workouts = new();
    [ObservableProperty] private Workout? _workout1;
    [ObservableProperty] private Workout? _workout2;
    [ObservableProperty] private WorkoutComparisonResult? _result1;
    [ObservableProperty] private WorkoutComparisonResult? _result2;
    [ObservableProperty] private string _winner = string.Empty;

    public ComparisonViewModel(WorkoutService workoutService, ComparisonService comparisonService)
    {
        _workoutService = workoutService;
        _comparisonService = comparisonService;
        LoadWorkouts();
    }

    [RelayCommand]
    private void LoadWorkouts()
    {
        Workouts = new ObservableCollection<Workout>(
            _workoutService.GetList().Where(w => w.IsCompleted));
    }

    [RelayCommand]
    private void Compare()
    {
        if (Workout1 == null || Workout2 == null) return;
        var (first, second, winner) = _comparisonService.Compare(Workout1.Id, Workout2.Id);
        Result1 = first;
        Result2 = second;
        Winner = winner;
    }
}
