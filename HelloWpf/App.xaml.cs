using System.Configuration;
using System.Data;
using System.Windows;

namespace HelloWpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var viewModel = new MainViewModel(new NativeGreetingService());
        new MainWindow { DataContext = viewModel }.Show();
    }
}

