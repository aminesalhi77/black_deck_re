namespace System.Net.Configuration;

public sealed class HttpListenerTimeoutsElement : ConfigurationElement
{

	public TimeSpan DrainEntityBody
	{
		 get { } //Length: 56
	}

	public TimeSpan EntityBody
	{
		 get { } //Length: 56
	}

	public TimeSpan HeaderWait
	{
		 get { } //Length: 56
	}

	public TimeSpan IdleConnection
	{
		 get { } //Length: 56
	}

	public long MinSendBytesPerSecond
	{
		 get { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public TimeSpan RequestQueue
	{
		 get { } //Length: 56
	}

	public HttpListenerTimeoutsElement() { }

	public TimeSpan get_DrainEntityBody() { }

	public TimeSpan get_EntityBody() { }

	public TimeSpan get_HeaderWait() { }

	public TimeSpan get_IdleConnection() { }

	public long get_MinSendBytesPerSecond() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public TimeSpan get_RequestQueue() { }

}

