namespace System.Net;

internal class StaticProxy : ProxyChain
{
	private Uri m_Proxy; //Field offset: 0x38

	internal StaticProxy(Uri destination, Uri proxy) { }

	protected virtual bool GetNextProxy(out Uri proxy) { }

}

