namespace Cysharp.Text;

internal readonly struct Utf16FormatSegment
{
	public readonly int Offset = 0;

	public readonly int Count = 0;

	public readonly int FormatIndex = 0;

	public readonly int Alignment = 0;

	public bool IsFormatArgument => false;

	public Utf16FormatSegment(int offset, int count, int formatIndex, int alignment)
	{
	}
}
