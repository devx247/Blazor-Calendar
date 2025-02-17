using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Blazor.Contracts.ViewModels.Base;

public abstract class BaseViewModel : INotifyPropertyChanged, IDisposable, IAsyncDisposable
{
	public bool IsBusy { get; set; }
	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged(string? propertyName, object? oldvalue, object? newValue)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs2(propertyName, oldvalue, newValue));
	}

	protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value)) return false;

		T oldVal = field;
		field = value;

		OnPropertyChanged(propertyName ,oldVal, value);

		return true;
	}


	public void Dispose()
	{
		DisposeCore(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void DisposeCore(bool disposing)
	{
		if (disposing)
		{
			// Release any managed resources
		}

		// Release unmanaged resources
	}

	protected virtual ValueTask DisposeAsyncCore()
	{
		return ValueTask.CompletedTask;
	}

	public async ValueTask DisposeAsync()
	{
		await DisposeAsyncCore().ConfigureAwait(continueOnCapturedContext: false);

		DisposeCore(disposing: false);
		GC.SuppressFinalize(this);
	}
}

public class PropertyChangedEventArgs2(string? propertyName, object? oldValue, object? newValue)
	: PropertyChangedEventArgs(propertyName)
{
	public object? OldValue { get; } = oldValue;
	public object? NewValue { get; } = newValue;
}