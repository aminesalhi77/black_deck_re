namespace System.Net;

internal class DirectProxy : ProxyChain
{
	private bool m_ProxyRetrieved;

	internal DirectProxy(Uri destination)
		: base(null)
	{
	}

	protected override bool GetNextProxy(out Uri proxy)
	{
		proxy = null;
		return false;
	}
}
