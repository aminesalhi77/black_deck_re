namespace System.Xml;

internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
{
	internal override int DecodedCount => 0;

	internal override bool IsFull => false;

	internal override void SetNextOutputBuffer(Array array, int offset, int len)
	{
	}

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
}
