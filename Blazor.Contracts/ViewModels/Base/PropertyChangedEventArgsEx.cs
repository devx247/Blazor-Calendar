using System.ComponentModel;

namespace Blazor.Contracts.ViewModels.Base;

public class PropertyChangedEventArgsEx(string? propertyName, object? oldValue, object? newValue)
    : PropertyChangedEventArgs(propertyName)
{
    public object? OldValue { get; } = oldValue;
    public object? NewValue { get; } = newValue;
}