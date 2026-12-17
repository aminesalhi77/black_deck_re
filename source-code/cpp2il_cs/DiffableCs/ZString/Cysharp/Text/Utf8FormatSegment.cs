namespace Cysharp.Text;

[IsReadOnly]
internal struct Utf8FormatSegment
{
	public readonly int Offset; //Field offset: 0x0
	public readonly int Count; //Field offset: 0x4
	public readonly int FormatIndex; //Field offset: 0x8
	public readonly StandardFormat StandardFormat; //Field offset: 0xC
	public readonly int Alignment; //Field offset: 0x10

	public bool IsFormatArgument
	{
		 get { } //Length: 16
	}

	public Utf8FormatSegment(int offset, int count, int formatIndex, StandardFormat format, int alignment) { }

	public bool get_IsFormatArgument() { }

}

