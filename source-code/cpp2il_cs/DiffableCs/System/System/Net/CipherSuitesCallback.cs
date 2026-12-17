namespace System.Net;

[Obsolete("This API is no longer supported.")]
public sealed class CipherSuitesCallback : MulticastDelegate
{

	public CipherSuitesCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(SecurityProtocolType protocol, IEnumerable<String> allCiphers, AsyncCallback callback, object object) { }

	public override IEnumerable<String> EndInvoke(IAsyncResult result) { }

	public override IEnumerable<String> Invoke(SecurityProtocolType protocol, IEnumerable<String> allCiphers) { }

}

