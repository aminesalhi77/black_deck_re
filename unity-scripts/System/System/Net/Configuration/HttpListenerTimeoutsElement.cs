using System.Configuration;

namespace System.Net.Configuration;

public sealed class HttpListenerTimeoutsElement : ConfigurationElement
{
	public TimeSpan DrainEntityBody => default;

	public TimeSpan EntityBody => default;

	public TimeSpan HeaderWait => default;

	public TimeSpan IdleConnection => default;

	public long MinSendBytesPerSecond => 0L;

	protected override ConfigurationPropertyCollection Properties => null;

	public TimeSpan RequestQueue => default;
}
