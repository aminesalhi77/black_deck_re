namespace System.Net;

internal class NetConfig : ICloneable
{
	internal bool ipv6Enabled; //Field offset: 0x10
	internal int MaxResponseHeadersLength; //Field offset: 0x14

	internal NetConfig() { }

	private override object System.ICloneable.Clone() { }

}

