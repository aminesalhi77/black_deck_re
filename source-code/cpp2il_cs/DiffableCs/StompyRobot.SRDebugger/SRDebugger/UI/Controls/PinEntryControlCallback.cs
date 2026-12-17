namespace SRDebugger.UI.Controls;

public sealed class PinEntryControlCallback : MulticastDelegate
{

	public PinEntryControlCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IList<Int32> result, bool didCancel, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(IList<Int32> result, bool didCancel) { }

}

