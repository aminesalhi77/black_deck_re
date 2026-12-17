namespace System.Net;

internal class ProxyScriptChain : ProxyChain
{
	private WebProxy m_Proxy; //Field offset: 0x38
	private Uri[] m_ScriptProxies; //Field offset: 0x40
	private int m_CurrentIndex; //Field offset: 0x48
	private int m_SyncStatus; //Field offset: 0x4C

	internal ProxyScriptChain(WebProxy proxy, Uri destination) { }

	internal virtual void Abort() { }

	protected virtual bool GetNextProxy(out Uri proxy) { }

}

