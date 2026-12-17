namespace SRDebugger.Services;

public sealed class ConsoleUpdatedEventHandler : MulticastDelegate
{

	public ConsoleUpdatedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IConsoleService console, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(IConsoleService console) { }

}

