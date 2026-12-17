using System.Runtime.CompilerServices;
using System.Threading;

namespace System;

public class Progress<T> : IProgress<T>
{
	private readonly SynchronizationContext _synchronizationContext;

	private readonly Action<T> _handler;

	private readonly SendOrPostCallback _invokeHandlers;

	[CompilerGenerated]
	private EventHandler<T> ProgressChanged;

	public Progress()
	{
	}

	public Progress(Action<T> handler)
	{
	}

	protected virtual void OnReport(T value)
	{
	}

	void IProgress<T>.Report(T value)
	{
	}

	private void InvokeHandlers(object state)
	{
	}
}
