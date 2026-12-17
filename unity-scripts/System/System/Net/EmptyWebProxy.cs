namespace System.Net;

[Serializable]
internal sealed class EmptyWebProxy : IAutoWebProxy, IWebProxy
{
	[NonSerialized]
	private ICredentials m_credentials;

	public ICredentials Credentials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Uri GetProxy(Uri uri)
	{
		return null;
	}

	public bool IsBypassed(Uri uri)
	{
		return false;
	}

	ProxyChain IAutoWebProxy.GetProxies(Uri destination)
	{
		return null;
	}
}
