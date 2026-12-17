namespace System.Net.Mime;

internal class WriteStateInfoBase
{
	protected readonly byte[] _header;

	protected readonly byte[] _footer;

	protected readonly int _maxLineLength;

	protected byte[] _buffer;

	protected int _currentLineLength;

	protected int _currentBufferUsed;

	internal int FooterLength => 0;

	internal byte[] Footer => null;

	internal byte[] Header => null;

	internal byte[] Buffer => null;

	internal int Length => 0;

	internal int CurrentLineLength => 0;

	internal int MaxLineLength => 0;

	internal WriteStateInfoBase()
	{
	}

	private void EnsureSpaceInBuffer(int moreBytes)
	{
	}

	internal void Append(byte aByte)
	{
	}

	internal void Append(params byte[] bytes)
	{
	}

	internal void AppendCRLF(bool includeSpace)
	{
	}

	internal void AppendHeader()
	{
	}

	internal void AppendFooter()
	{
	}

	internal void Reset()
	{
	}
}
