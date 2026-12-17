namespace SRDebugger.Services;

public sealed class BugReportCompleteCallback : MulticastDelegate
{

	public BugReportCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool didSucceed, string errorMessage, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(bool didSucceed, string errorMessage) { }

}

