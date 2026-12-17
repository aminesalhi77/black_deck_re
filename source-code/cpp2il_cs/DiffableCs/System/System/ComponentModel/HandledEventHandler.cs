namespace System.ComponentModel;

public sealed class HandledEventHandler : MulticastDelegate
{

	public HandledEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, HandledEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, HandledEventArgs e) { }

}

