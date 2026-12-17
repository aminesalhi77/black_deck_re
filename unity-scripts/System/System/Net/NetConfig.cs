namespace System.Net;

internal class NetConfig : ICloneable
{
	internal bool ipv6Enabled;

	internal int MaxResponseHeadersLength;

	internal NetConfig()
	{
	}

	object ICloneable.Clone()
	{
		return null;
	}
}
