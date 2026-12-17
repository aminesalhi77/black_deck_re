namespace System.Net;

internal interface IWebProxyFinder : IDisposable
{

	public bool IsValid
	{
		 get { } //Length: 0
	}

	public void Abort() { }

	public bool get_IsValid() { }

	public bool GetProxies(Uri destination, out IList<String>& proxyList) { }

	public void Reset() { }

}

