namespace System.Net;

public interface IWebProxyScript
{

	public void Close() { }

	public bool Load(Uri scriptLocation, string script, Type helperType) { }

	public string Run(string url, string host) { }

}

