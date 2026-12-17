namespace SRDebugger.Services;

public sealed class BugReportProgressCallback : MulticastDelegate
{

	public BugReportProgressCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(float progress, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(float progress) { }

}

