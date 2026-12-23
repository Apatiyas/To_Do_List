using System;
using System.Windows.Input;

namespace To_Do_List.Commands;

public class RelayCommand(Action<object?> execute, Func<bool>? canExecute = null) : ICommand
{
    private readonly Func<bool>? _canExecute = canExecute;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => execute.Invoke(parameter);
    public event EventHandler? CanExecuteChanged;
}