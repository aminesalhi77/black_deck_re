using System.Buffers;

namespace Cysharp.Text;

internal readonly struct Utf8FormatSegment
{
	public readonly int Offset = 0;

	public readonly int Count = 0;

	public readonly int FormatIndex = 0;

	public readonly StandardFormat StandardFormat = default;

	public readonly int Alignment = 0;

	public bool IsFormatArgument => false;

	public Utf8FormatSegment(int offset, int count, int formatIndex, StandardFormat format, int alignment)
	{
	}
}
