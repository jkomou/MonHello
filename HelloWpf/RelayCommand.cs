using System.Windows.Input;

namespace HelloWpf;

public sealed class RelayCommand(Action execute) : ICommand
{
    public event EventHandler? CanExecuteChanged { add { } remove { } }
    public bool CanExecute(object? parameter) => true;   // bouton toujours actif
    public void Execute(object? parameter) => execute();
}