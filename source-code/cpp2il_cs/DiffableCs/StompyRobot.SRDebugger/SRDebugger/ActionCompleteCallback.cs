namespace SRDebugger;

public sealed class ActionCompleteCallback : MulticastDelegate
{

	public ActionCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool success, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(bool success) { }

}

