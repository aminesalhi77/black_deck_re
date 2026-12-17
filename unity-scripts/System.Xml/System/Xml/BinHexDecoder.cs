namespace System.Xml;

internal class BinHexDecoder : IncrementalReadDecoder
{
	private byte[] buffer;

	private int startIndex;

	private int curIndex;

	private int endIndex;

	private bool hasHalfByteCached;

	private byte cachedHalfByte;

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

	public static byte[] Decode(char[] chars, bool allowOddChars)
	{
		return null;
	}

	private unsafe static void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, ref bool hasHalfByteCached, ref byte cachedHalfByte, out int charsDecoded, out int bytesDecoded)
	{
		charsDecoded = default;
		bytesDecoded = default;
	}
}
