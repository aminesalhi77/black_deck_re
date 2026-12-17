namespace System.Net;

internal sealed class EmptyWebProxy : IAutoWebProxy, IWebProxy
{
	private ICredentials m_credentials; //Field offset: 0x10

	public override ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EmptyWebProxy() { }

	public override ICredentials get_Credentials() { }

	public override Uri GetProxy(Uri uri) { }

	public override bool IsBypassed(Uri uri) { }

	public override void set_Credentials(ICredentials value) { }

	private override ProxyChain System.Net.IAutoWebProxy.GetProxies(Uri destination) { }

}

