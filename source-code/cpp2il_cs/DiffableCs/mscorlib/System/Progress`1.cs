namespace System;

public class Progress : IProgress<T>
{
	private readonly SynchronizationContext _synchronizationContext; //Field offset: 0x0
	private readonly Action<T> _handler; //Field offset: 0x0
	private readonly SendOrPostCallback _invokeHandlers; //Field offset: 0x0
	[CompilerGenerated]
	private EventHandler<T> ProgressChanged; //Field offset: 0x0

	public Progress`1() { }

	public Progress`1(Action<T> handler) { }

	private void InvokeHandlers(object state) { }

	protected override void OnReport(T value) { }

	private override void System.IProgress<T>.Report(T value) { }

}

