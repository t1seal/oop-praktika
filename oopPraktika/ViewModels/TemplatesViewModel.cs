using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oopPraktika.Models;
using oopPraktika.Services;

namespace oopPraktika.ViewModels;

public partial class TemplatesViewModel : ObservableObject
{
    private readonly TemplateService _templateService;

    [ObservableProperty] private ObservableCollection<WorkoutTemplate> _templates = new();
    [ObservableProperty] private WorkoutTemplate? _selectedTemplate;
    [ObservableProperty] private string _newWorkoutName = string.Empty;
    [ObservableProperty] private DateTime _newWorkoutDate = DateTime.Today;

    public event Action<int>? WorkoutCreated;

    public TemplatesViewModel(TemplateService templateService)
    {
        _templateService = templateService;
        LoadTemplates();
    }

    [RelayCommand]
    private void LoadTemplates()
    {
        Templates = new ObservableCollection<WorkoutTemplate>(_templateService.GetAll());
        SelectedTemplate = Templates.FirstOrDefault();
        if (SelectedTemplate != null)
            NewWorkoutName = SelectedTemplate.Name;
    }

    partial void OnSelectedTemplateChanged(WorkoutTemplate? value)
    {
        if (value != null)
            NewWorkoutName = value.Name;
    }

    [RelayCommand]
    private void CreateWorkoutFromTemplate()
    {
        if (SelectedTemplate == null) return;
        var workout = _templateService.CreateWorkoutFromTemplate(
            SelectedTemplate.Id,
            string.IsNullOrWhiteSpace(NewWorkoutName) ? SelectedTemplate.Name : NewWorkoutName,
            NewWorkoutDate);
        WorkoutCreated?.Invoke(workout.Id);
    }

    [RelayCommand]
    private void DeleteTemplate()
    {
        if (SelectedTemplate == null) return;
        _templateService.Delete(SelectedTemplate.Id);
        LoadTemplates();
    }
}
