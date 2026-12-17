namespace System.ComponentModel;

public sealed class CancelEventHandler : MulticastDelegate
{

	public CancelEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, CancelEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, CancelEventArgs e) { }

}

