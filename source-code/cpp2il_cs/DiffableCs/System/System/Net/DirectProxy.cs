namespace System.Net;

internal class DirectProxy : ProxyChain
{
	private bool m_ProxyRetrieved; //Field offset: 0x38

	internal DirectProxy(Uri destination) { }

	protected virtual bool GetNextProxy(out Uri proxy) { }

}

