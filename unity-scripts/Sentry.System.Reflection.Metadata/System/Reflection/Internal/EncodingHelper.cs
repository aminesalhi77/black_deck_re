using System.Reflection.Metadata;
using System.Text;

namespace System.Reflection.Internal;

internal static class EncodingHelper
{
	internal unsafe delegate string Encoding_GetString(Encoding encoding, byte* bytes, int byteCount);

	private unsafe delegate string String_CreateStringFromEncoding(byte* bytes, int byteCount, Encoding encoding);

	private static readonly ObjectPool<byte[]> s_pool;

	private static Encoding_GetString s_getStringPlatform;

	public unsafe static string DecodeUtf8(byte* bytes, int byteCount, byte[] prefix, MetadataStringDecoder utf8Decoder)
	{
		return null;
	}

	private unsafe static string DecodeUtf8Prefixed(byte* bytes, int byteCount, byte[] prefix, MetadataStringDecoder utf8Decoder)
	{
		return null;
	}

	private static byte[] AcquireBuffer(int byteCount)
	{
		return null;
	}

	private static void ReleaseBuffer(byte[] buffer)
	{
	}

	private static Encoding_GetString LoadGetStringPlatform()
	{
		return null;
	}

	private unsafe static string GetStringUsingCreateStringFromEncoding(String_CreateStringFromEncoding createStringFromEncoding, byte* bytes, int byteCount, Encoding encoding)
	{
		return null;
	}
}
