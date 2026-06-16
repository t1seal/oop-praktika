using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Xml.Linq;
using oopPraktika.Data;
using oopPraktika.Services;
using oopPraktika.ViewModels;
using oopPraktika.Views;
using Microsoft.Extensions.DependencyInjection;

namespace oopPraktika;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        Services = serviceCollection.BuildServiceProvider();

        using var db = new AppDbContext();
        DbInitializer.Initialize(db);

        LoadMainWindowResources();

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    private static void LoadMainWindowResources()
    {
        var resources = LoadResourceDictionaryFromMainWindowXaml();
        foreach (System.Collections.DictionaryEntry item in resources)
            Current.Resources[item.Key] = item.Value;
    }

    private static ResourceDictionary LoadResourceDictionaryFromMainWindowXaml()
    {
        using var stream = OpenMainWindowXamlStream();
        var doc = XDocument.Load(stream);

        var resourcesElement = doc.Root?
            .Elements()
            .FirstOrDefault(e => e.Name.LocalName == "Window.Resources")
            ?? throw new InvalidOperationException("MainWindow.xaml does not contain Window.Resources.");

        XNamespace presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";

        var innerXaml = string.Concat(
            resourcesElement.Nodes().Select(n => n.ToString(SaveOptions.DisableFormatting)));

        var resourceDictionaryXaml =
            $"<ResourceDictionary xmlns=\"{presentation}\" xmlns:x=\"{x}\">{innerXaml}</ResourceDictionary>";

        using var stringReader = new StringReader(resourceDictionaryXaml);
        using var xmlReader = System.Xml.XmlReader.Create(stringReader);
        return (ResourceDictionary)XamlReader.Load(xmlReader);
    }

    private static Stream OpenMainWindowXamlStream()
    {
        var assembly = typeof(MainWindow).Assembly;
        var embedded = assembly.GetManifestResourceStream("MainWindow.Resources.xaml");
        if (embedded != null)
            return embedded;

        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "MainWindow.xaml");
            if (File.Exists(candidate))
                return File.OpenRead(candidate);
        }

        throw new FileNotFoundException("MainWindow.xaml could not be located for resource loading.");
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ExerciseService>();
        services.AddSingleton<WorkoutService>();
        services.AddSingleton<ProgressService>();
        services.AddSingleton<StatisticsService>();
        services.AddSingleton<OneRmService>();
        services.AddSingleton<TemplateService>();
        services.AddSingleton<ComparisonService>();

        services.AddTransient<ExercisesViewModel>();
        services.AddTransient<WorkoutsViewModel>();
        services.AddTransient<ConstructorViewModel>();
        services.AddTransient<ExecutionViewModel>();
        services.AddTransient<ProgressViewModel>();
        services.AddTransient<CalendarViewModel>();
        services.AddTransient<StatisticsViewModel>();
        services.AddTransient<TemplatesViewModel>();
        services.AddTransient<ComparisonViewModel>();

        services.AddTransient<ExercisesView>();
        services.AddTransient<WorkoutsView>();
        services.AddTransient<ConstructorView>();
        services.AddTransient<ExecutionView>();
        services.AddTransient<ProgressView>();
        services.AddTransient<CalendarView>();
        services.AddTransient<StatisticsView>();
        services.AddTransient<TemplatesView>();
        services.AddTransient<ComparisonView>();

        services.AddSingleton<MainWindow>();
    }
}
