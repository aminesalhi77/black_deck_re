namespace System.Net;

[EditorBrowsable(EditorBrowsableState::Never (1))]
public sealed class WriteStreamClosedEventHandler : MulticastDelegate
{

	public WriteStreamClosedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, WriteStreamClosedEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, WriteStreamClosedEventArgs e) { }

}

