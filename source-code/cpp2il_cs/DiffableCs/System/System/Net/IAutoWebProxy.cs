namespace System.Net;

internal interface IAutoWebProxy : IWebProxy
{

	public ProxyChain GetProxies(Uri destination) { }

}

