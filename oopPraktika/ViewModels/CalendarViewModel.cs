using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public class CalendarDayItem
{
    public int Day { get; set; }
    public bool IsCurrentMonth { get; set; }
    public bool HasWorkout { get; set; }
    public bool IsToday { get; set; }
    public DateTime Date { get; set; }
}

public partial class CalendarViewModel : ObservableObject
{
    private readonly WorkoutService _workoutService;

    [ObservableProperty] private int _year = DateTime.Today.Year;
    [ObservableProperty] private int _month = DateTime.Today.Month;
    [ObservableProperty] private string _monthTitle = string.Empty;
    [ObservableProperty] private ObservableCollection<CalendarDayItem> _days = new();
    [ObservableProperty] private ObservableCollection<Workout> _dayWorkouts = new();
    [ObservableProperty] private CalendarDayItem? _selectedDay;

    public CalendarViewModel(WorkoutService workoutService)
    {
        _workoutService = workoutService;
        BuildCalendar();
    }

    [RelayCommand]
    private void PreviousMonth()
    {
        var date = new DateTime(Year, Month, 1).AddMonths(-1);
        Year = date.Year;
        Month = date.Month;
        BuildCalendar();
    }

    [RelayCommand]
    private void NextMonth()
    {
        var date = new DateTime(Year, Month, 1).AddMonths(1);
        Year = date.Year;
        Month = date.Month;
        BuildCalendar();
    }

    [RelayCommand]
    private void BuildCalendar()
    {
        var culture = new System.Globalization.CultureInfo("uk-UA");
        MonthTitle = culture.DateTimeFormat.GetMonthName(Month) + " " + Year;

        var workoutDates = _workoutService.GetWorkoutDatesInMonth(Year, Month);
        var firstDay = new DateTime(Year, Month, 1);
        var daysInMonth = DateTime.DaysInMonth(Year, Month);
        var startOffset = ((int)firstDay.DayOfWeek + 6) % 7;

        var items = new List<CalendarDayItem>();

        for (int i = 0; i < startOffset; i++)
        {
            var date = firstDay.AddDays(-(startOffset - i));
            items.Add(new CalendarDayItem { Day = date.Day, IsCurrentMonth = false, Date = date });
        }

        for (int d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(Year, Month, d);
            items.Add(new CalendarDayItem
            {
                Day = d,
                IsCurrentMonth = true,
                HasWorkout = workoutDates.Contains(date),
                IsToday = date == DateTime.Today,
                Date = date
            });
        }

        while (items.Count % 7 != 0)
        {
            var last = items[^1].Date.AddDays(1);
            items.Add(new CalendarDayItem { Day = last.Day, IsCurrentMonth = false, Date = last });
        }

        Days = new ObservableCollection<CalendarDayItem>(items);
    }

    [RelayCommand]
    private void SelectDay(CalendarDayItem? day)
    {
        if (day == null || !day.IsCurrentMonth) return;
        SelectedDay = day;
        var workouts = _workoutService.GetAll(day.Date, day.Date);
        DayWorkouts = new ObservableCollection<Workout>(workouts);
    }
}
