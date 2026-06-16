using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class StatisticsViewModel : ObservableObject
{
    private readonly StatisticsService _statisticsService;

    [ObservableProperty] private int _year = DateTime.Today.Year;
    [ObservableProperty] private int _month = DateTime.Today.Month;
    [ObservableProperty] private double _totalTonnage;
    [ObservableProperty] private int _workoutCount;
    [ObservableProperty] private int _completedCount;
    [ObservableProperty] private string _monthTitle = string.Empty;

    public StatisticsViewModel(StatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
        LoadStatistics();
    }

    [RelayCommand]
    private void LoadStatistics()
    {
        var culture = new System.Globalization.CultureInfo("uk-UA");
        MonthTitle = culture.DateTimeFormat.GetMonthName(Month) + " " + Year;
        TotalTonnage = Math.Round(_statisticsService.GetTotalTonnage(Year, Month), 1);
        WorkoutCount = _statisticsService.GetWorkoutCount(Year, Month);
        CompletedCount = _statisticsService.GetCompletedWorkoutCount(Year, Month);
    }

    [RelayCommand]
    private void PreviousMonth()
    {
        var date = new DateTime(Year, Month, 1).AddMonths(-1);
        Year = date.Year;
        Month = date.Month;
        LoadStatistics();
    }

    [RelayCommand]
    private void NextMonth()
    {
        var date = new DateTime(Year, Month, 1).AddMonths(1);
        Year = date.Year;
        Month = date.Month;
        LoadStatistics();
    }
}
