namespace Cysharp.Net.Http;

internal unsafe struct StringBuffer(byte* ptr, int length)
{
	public unsafe byte* ptr = null;

	public int length = 0;
}
