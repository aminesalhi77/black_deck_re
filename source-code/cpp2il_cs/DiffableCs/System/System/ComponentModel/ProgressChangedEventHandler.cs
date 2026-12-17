namespace System.ComponentModel;

public sealed class ProgressChangedEventHandler : MulticastDelegate
{

	public ProgressChangedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, ProgressChangedEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, ProgressChangedEventArgs e) { }

}

