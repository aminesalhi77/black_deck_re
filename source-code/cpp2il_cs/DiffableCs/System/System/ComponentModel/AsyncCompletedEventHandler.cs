namespace System.ComponentModel;

public sealed class AsyncCompletedEventHandler : MulticastDelegate
{

	public AsyncCompletedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, AsyncCompletedEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, AsyncCompletedEventArgs e) { }

}

