namespace System.Net;

internal sealed class HttpAbortDelegate : MulticastDelegate
{

	public HttpAbortDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HttpWebRequest request, WebException webException, AsyncCallback callback, object object) { }

	public override bool EndInvoke(IAsyncResult result) { }

	public override bool Invoke(HttpWebRequest request, WebException webException) { }

}

