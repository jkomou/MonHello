using System.ComponentModel;

namespace HelloWpf;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private string _greeting = "";

    public MainViewModel(IGreetingService service)
    {
        GreetCommand = new RelayCommand(() => Greeting = service.Greet(Name));
    }

    public string Name { get; set; } = "";
    public RelayCommand GreetCommand { get; }

    public string Greeting
    {
        get => _greeting;
        private set
        {
            _greeting = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Greeting)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}