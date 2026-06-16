using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class ProgressViewModel : ObservableObject
{
    private readonly ExerciseService _exerciseService;
    private readonly ProgressService _progressService;
    private readonly OneRmService _oneRmService;

    [ObservableProperty] private ObservableCollection<Exercise> _exercises = new();
    [ObservableProperty] private Exercise? _selectedExercise;
    [ObservableProperty] private ISeries[] _chartSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _xAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _yAxes = Array.Empty<Axis>();
    [ObservableProperty] private bool _hasChartData;
    [ObservableProperty] private bool _showEmptyMessage;

    [ObservableProperty] private double _oneRmWeight = 80;
    [ObservableProperty] private int _oneRmReps = 8;
    [ObservableProperty] private OneRmFormula _selectedFormula = OneRmFormula.Epley;
    [ObservableProperty] private double _calculatedOneRm;

    public OneRmFormula[] Formulas { get; } = Enum.GetValues<OneRmFormula>();

    public ProgressViewModel(ExerciseService exerciseService, ProgressService progressService, OneRmService oneRmService)
    {
        _exerciseService = exerciseService;
        _progressService = progressService;
        _oneRmService = oneRmService;
        LoadExercises();
        CalculateOneRm();
    }

    [RelayCommand]
    private void LoadExercises()
    {
        Exercises = new ObservableCollection<Exercise>(_exerciseService.GetAll());
        SelectedExercise = Exercises.FirstOrDefault();
        UpdateChart();
    }

    partial void OnSelectedExerciseChanged(Exercise? value) => UpdateChart();

    [RelayCommand]
    private void UpdateChart()
    {
        if (SelectedExercise == null)
        {
            ChartSeries = Array.Empty<ISeries>();
            XAxes = Array.Empty<Axis>();
            YAxes = Array.Empty<Axis>();
            HasChartData = false;
            ShowEmptyMessage = true;
            return;
        }

        var data = _progressService.GetWeightProgress(SelectedExercise.Id);
        if (data.Count == 0)
        {
            ChartSeries = Array.Empty<ISeries>();
            XAxes = Array.Empty<Axis>();
            YAxes = Array.Empty<Axis>();
            HasChartData = false;
            ShowEmptyMessage = true;
            return;
        }

        HasChartData = true;
        ShowEmptyMessage = false;

        ChartSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = data.Select(d => d.Weight).ToArray(),
                Name = "Вага (кг)",
                Fill = null,
                Stroke = new SolidColorPaint(SKColors.SteelBlue) { StrokeThickness = 3 },
                GeometryFill = new SolidColorPaint(SKColors.SteelBlue),
                GeometryStroke = new SolidColorPaint(SKColors.SteelBlue) { StrokeThickness = 2 }
            }
        };

        XAxes = new[]
        {
            new Axis
            {
                Labels = data.Select(d => d.Date.ToString("dd.MM")).ToArray(),
                LabelsRotation = 45
            }
        };

        YAxes = new[]
        {
            new Axis { Name = "Вага (кг)" }
        };
    }

    partial void OnOneRmWeightChanged(double value) => CalculateOneRm();
    partial void OnOneRmRepsChanged(int value) => CalculateOneRm();
    partial void OnSelectedFormulaChanged(OneRmFormula value) => CalculateOneRm();

    [RelayCommand]
    private void CalculateOneRm()
    {
        CalculatedOneRm = Math.Round(_oneRmService.Calculate(OneRmWeight, OneRmReps, SelectedFormula), 1);
    }
}
