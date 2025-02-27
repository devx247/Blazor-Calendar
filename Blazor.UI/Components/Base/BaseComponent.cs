using Microsoft.AspNetCore.Components;

namespace Blazor.UI.Components.Base;

public abstract class BaseComponent : ComponentBase, IDisposable, IAsyncDisposable
{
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