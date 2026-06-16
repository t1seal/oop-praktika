using System.Windows;
using oopPraktika.ViewModels;
using oopPraktika.Views;
using Microsoft.Extensions.DependencyInjection;

namespace oopPraktika;

public partial class MainWindow : Window
{
    private readonly ConstructorViewModel _constructorVm;
    private readonly WorkoutsViewModel _workoutsVm;
    private readonly TemplatesViewModel _templatesVm;
    private readonly ExecutionViewModel _executionVm;

    public MainWindow(
        ExercisesView exercisesView,
        WorkoutsView workoutsView,
        ConstructorView constructorView,
        ExecutionView executionView,
        ProgressView progressView,
        CalendarView calendarView,
        StatisticsView statisticsView,
        TemplatesView templatesView,
        ComparisonView comparisonView,
        ExercisesViewModel exercisesVm,
        WorkoutsViewModel workoutsVm,
        ConstructorViewModel constructorVm,
        ExecutionViewModel executionVm,
        ProgressViewModel progressVm,
        CalendarViewModel calendarVm,
        StatisticsViewModel statisticsVm,
        TemplatesViewModel templatesVm,
        ComparisonViewModel comparisonVm)
    {
        InitializeComponent();

        _constructorVm = constructorVm;
        _workoutsVm = workoutsVm;
        _templatesVm = templatesVm;
        _executionVm = executionVm;

        exercisesView.DataContext = exercisesVm;
        workoutsView.DataContext = workoutsVm;
        constructorView.DataContext = constructorVm;
        executionView.DataContext = executionVm;
        progressView.DataContext = progressVm;
        calendarView.DataContext = calendarVm;
        statisticsView.DataContext = statisticsVm;
        templatesView.DataContext = templatesVm;
        comparisonView.DataContext = comparisonVm;

        ExercisesTab.Content = exercisesView;
        WorkoutsTab.Content = workoutsView;
        ConstructorTab.Content = constructorView;
        ExecutionTab.Content = executionView;
        ProgressTab.Content = progressView;
        CalendarTab.Content = calendarView;
        StatisticsTab.Content = statisticsView;
        TemplatesTab.Content = templatesView;
        ComparisonTab.Content = comparisonView;

        workoutsVm.WorkoutSelectedForEdit += OnWorkoutSelectedForEdit;
        constructorVm.WorkoutExercisesSaved += _executionVm.RefreshExercisesIfWorkout;
        MainTabs.SelectionChanged += MainTabs_SelectionChanged;
    }

    private void MainTabs_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (MainTabs.SelectedIndex == 3 && _executionVm.SelectedWorkoutId.HasValue)
            _executionVm.RefreshExercisesIfWorkout(_executionVm.SelectedWorkoutId.Value);
    }

    private void OnWorkoutSelectedForEdit(int workoutId)
    {
        _constructorVm.SelectWorkout(workoutId);
        MainTabs.SelectedIndex = 2;
    }

    protected override void OnClosed(EventArgs e)
    {
        if (ExecutionTab.Content is FrameworkElement fe && fe.DataContext is ExecutionViewModel evm)
            evm.Dispose();
        base.OnClosed(e);
    }
}
