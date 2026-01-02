using System;
using System.Windows.Input;

namespace TaxCalculator.ViewModels;

/// <summary>
/// A simple implementation of ICommand for relay commands.
/// </summary>
public class RelayCommand : ICommand
{
    /// <summary>
    /// The action to execute when the command is invoked.
    /// </summary>
    private readonly Action _execute;

    /// <summary>
    /// Initializes a new instance of the RelayCommand class.
    /// </summary>
    /// <param name="execute">The action to execute when the command is invoked.</param>
    public RelayCommand(Action execute) => _execute = execute;

    /// <summary>
    /// Determines whether the command can execute.
    /// </summary>
    /// <param name="parameter">The parameter for the command.</param>
    /// <returns>Always returns true.</returns>
    public bool CanExecute(object parameter) => true;

    /// <summary>
    /// Executes the command.
    /// </summary>
    /// <param name="parameter">The parameter for the command.</param>
    public void Execute(object parameter) => _execute();

    /// <summary>
    /// Occurs when changes occur that affect whether or not the command should execute.
    /// </summary>
    public event EventHandler CanExecuteChanged;
}
