namespace System.Net;

internal class ProxyScriptChain : ProxyChain
{
	private WebProxy m_Proxy;

	private Uri[] m_ScriptProxies;

	private int m_CurrentIndex;

	private int m_SyncStatus;

	internal ProxyScriptChain(WebProxy proxy, Uri destination)
		: base(null)
	{
	}

	protected override bool GetNextProxy(out Uri proxy)
	{
		proxy = null;
		return false;
	}

	internal override void Abort()
	{
	}
}
