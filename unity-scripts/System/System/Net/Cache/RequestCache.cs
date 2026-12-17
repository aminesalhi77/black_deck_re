namespace System.Net.Cache;

internal abstract class RequestCache
{
	internal static readonly char[] LineSplits;

	private bool _IsPrivateCache;

	private bool _CanWrite;
}
