namespace Cysharp.Text;

[IsReadOnly]
internal struct Utf16FormatSegment
{
	public readonly int Offset; //Field offset: 0x0
	public readonly int Count; //Field offset: 0x4
	public readonly int FormatIndex; //Field offset: 0x8
	public readonly int Alignment; //Field offset: 0xC

	public bool IsFormatArgument
	{
		 get { } //Length: 16
	}

	public Utf16FormatSegment(int offset, int count, int formatIndex, int alignment) { }

	public bool get_IsFormatArgument() { }

}

