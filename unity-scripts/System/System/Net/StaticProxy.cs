namespace System.Net;

internal class StaticProxy : ProxyChain
{
	private Uri m_Proxy;

	internal StaticProxy(Uri destination, Uri proxy)
		: base(null)
	{
	}

	protected override bool GetNextProxy(out Uri proxy)
	{
		proxy = null;
		return false;
	}
}
