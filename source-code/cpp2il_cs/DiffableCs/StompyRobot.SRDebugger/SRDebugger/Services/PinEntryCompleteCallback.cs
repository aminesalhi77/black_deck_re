namespace SRDebugger.Services;

public sealed class PinEntryCompleteCallback : MulticastDelegate
{

	public PinEntryCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool validPinEntered, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(bool validPinEntered) { }

}

