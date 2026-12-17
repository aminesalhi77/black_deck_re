namespace System.Net.Configuration;

public sealed class WebProxyScriptElement : ConfigurationElement
{

	public int AutoConfigUrlRetryInterval
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public TimeSpan DownloadTimeout
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public WebProxyScriptElement() { }

	public int get_AutoConfigUrlRetryInterval() { }

	public TimeSpan get_DownloadTimeout() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	protected virtual void PostDeserialize() { }

	public void set_AutoConfigUrlRetryInterval(int value) { }

	public void set_DownloadTimeout(TimeSpan value) { }

}

