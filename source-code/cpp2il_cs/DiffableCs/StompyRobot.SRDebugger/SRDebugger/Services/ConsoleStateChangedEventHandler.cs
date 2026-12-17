namespace SRDebugger.Services;

public sealed class ConsoleStateChangedEventHandler : MulticastDelegate
{

	public ConsoleStateChangedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(LogType logType, bool newState, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(LogType logType, bool newState) { }

}

