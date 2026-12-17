namespace System.Net.Mime;

internal class WriteStateInfoBase
{
	protected readonly Byte[] _header; //Field offset: 0x10
	protected readonly Byte[] _footer; //Field offset: 0x18
	protected readonly int _maxLineLength; //Field offset: 0x20
	protected Byte[] _buffer; //Field offset: 0x28
	protected int _currentLineLength; //Field offset: 0x30
	protected int _currentBufferUsed; //Field offset: 0x34

	internal Byte[] Buffer
	{
		internal get { } //Length: 8
	}

	internal int CurrentLineLength
	{
		internal get { } //Length: 8
	}

	internal Byte[] Footer
	{
		internal get { } //Length: 8
	}

	internal int FooterLength
	{
		internal get { } //Length: 28
	}

	internal Byte[] Header
	{
		internal get { } //Length: 8
	}

	internal int Length
	{
		internal get { } //Length: 8
	}

	internal int MaxLineLength
	{
		internal get { } //Length: 8
	}

	internal WriteStateInfoBase() { }

	internal void Append(byte aByte) { }

	internal void Append(Byte[] bytes) { }

	internal void AppendCRLF(bool includeSpace) { }

	internal void AppendFooter() { }

	internal void AppendHeader() { }

	private void EnsureSpaceInBuffer(int moreBytes) { }

	internal Byte[] get_Buffer() { }

	internal int get_CurrentLineLength() { }

	internal Byte[] get_Footer() { }

	internal int get_FooterLength() { }

	internal Byte[] get_Header() { }

	internal int get_Length() { }

	internal int get_MaxLineLength() { }

	internal void Reset() { }

}

