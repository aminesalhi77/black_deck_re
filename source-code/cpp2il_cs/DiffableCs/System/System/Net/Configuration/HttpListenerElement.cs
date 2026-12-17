namespace System.Net.Configuration;

public sealed class HttpListenerElement : ConfigurationElement
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public HttpListenerTimeoutsElement Timeouts
	{
		 get { } //Length: 56
	}

	public bool UnescapeRequestUrl
	{
		 get { } //Length: 56
	}

	public HttpListenerElement() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public HttpListenerTimeoutsElement get_Timeouts() { }

	public bool get_UnescapeRequestUrl() { }

}

