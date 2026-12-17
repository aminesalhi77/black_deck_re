namespace System.Net;

public sealed class DownloadDataCompletedEventHandler : MulticastDelegate
{

	public DownloadDataCompletedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, DownloadDataCompletedEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, DownloadDataCompletedEventArgs e) { }

}

