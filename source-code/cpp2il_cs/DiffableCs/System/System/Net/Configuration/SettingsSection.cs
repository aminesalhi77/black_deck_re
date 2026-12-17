namespace System.Net.Configuration;

public sealed class SettingsSection : ConfigurationSection
{

	public HttpListenerElement HttpListener
	{
		 get { } //Length: 56
	}

	public HttpWebRequestElement HttpWebRequest
	{
		 get { } //Length: 56
	}

	public Ipv6Element Ipv6
	{
		 get { } //Length: 56
	}

	public PerformanceCountersElement PerformanceCounters
	{
		 get { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public ServicePointManagerElement ServicePointManager
	{
		 get { } //Length: 56
	}

	public SocketElement Socket
	{
		 get { } //Length: 56
	}

	public WebProxyScriptElement WebProxyScript
	{
		 get { } //Length: 56
	}

	public WebUtilityElement WebUtility
	{
		 get { } //Length: 56
	}

	public WindowsAuthenticationElement WindowsAuthentication
	{
		 get { } //Length: 56
	}

	public SettingsSection() { }

	public HttpListenerElement get_HttpListener() { }

	public HttpWebRequestElement get_HttpWebRequest() { }

	public Ipv6Element get_Ipv6() { }

	public PerformanceCountersElement get_PerformanceCounters() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public ServicePointManagerElement get_ServicePointManager() { }

	public SocketElement get_Socket() { }

	public WebProxyScriptElement get_WebProxyScript() { }

	public WebUtilityElement get_WebUtility() { }

	public WindowsAuthenticationElement get_WindowsAuthentication() { }

}

