namespace System.Xml;

internal class ReadContentAsBinaryHelper
{
	private enum State
	{
		None = 0,
		InReadContent = 1,
		InReadElementContent = 2
	}

	private XmlReader reader;

	private State state;

	private int valueOffset;

	private bool isEnd;

	private bool canReadValueChunk;

	private char[] valueChunk;

	private int valueChunkLength;

	private IncrementalReadDecoder decoder;

	private Base64Decoder base64Decoder;

	internal ReadContentAsBinaryHelper(XmlReader reader)
	{
	}

	internal static ReadContentAsBinaryHelper CreateOrReset(ReadContentAsBinaryHelper helper, XmlReader reader)
	{
		return null;
	}

	internal int ReadContentAsBase64(byte[] buffer, int index, int count)
	{
		return 0;
	}

	internal void Finish()
	{
	}

	internal void Reset()
	{
	}

	private bool Init()
	{
		return false;
	}

	private void InitBase64Decoder()
	{
	}

	private int ReadContentAsBinary(byte[] buffer, int index, int count)
	{
		return 0;
	}

	private bool MoveToNextContentNode(bool moveIfOnContentNode)
	{
		return false;
	}
}
