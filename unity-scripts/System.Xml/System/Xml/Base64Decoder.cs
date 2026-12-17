namespace System.Xml;

internal class Base64Decoder : IncrementalReadDecoder
{
	private byte[] buffer;

	private int startIndex;

	private int curIndex;

	private int endIndex;

	private int bits;

	private int bitsFilled;

	private static readonly string CharsBase64;

	private static readonly byte[] MapBase64;

	internal override int DecodedCount => 0;

	internal override bool IsFull => false;

	internal override int Decode(char[] chars, int startPos, int len)
	{
		return 0;
	}

	internal override int Decode(string str, int startPos, int len)
	{
		return 0;
	}

	internal override void Reset()
	{
	}

	internal override void SetNextOutputBuffer(Array buffer, int index, int count)
	{
	}

	private static byte[] ConstructMapBase64()
	{
		return null;
	}

	private unsafe void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, out int charsDecoded, out int bytesDecoded)
	{
		charsDecoded = default;
		bytesDecoded = default;
	}
}
