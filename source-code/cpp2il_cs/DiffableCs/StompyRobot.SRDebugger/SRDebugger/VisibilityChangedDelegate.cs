namespace SRDebugger;

public sealed class VisibilityChangedDelegate : MulticastDelegate
{

	public VisibilityChangedDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool isVisible, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(bool isVisible) { }

}

