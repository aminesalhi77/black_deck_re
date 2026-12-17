namespace System.Net.Cache;

internal abstract class RequestCache
{
	internal static readonly Char[] LineSplits; //Field offset: 0x0
	private bool _IsPrivateCache; //Field offset: 0x10
	private bool _CanWrite; //Field offset: 0x11

	private static RequestCache() { }

}

