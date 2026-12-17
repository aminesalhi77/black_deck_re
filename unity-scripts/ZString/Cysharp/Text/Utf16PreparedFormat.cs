using System.Buffers;

namespace Cysharp.Text;

public sealed class Utf16PreparedFormat<T1, T2> where T1 : notnull where T2 : notnull
{
	private readonly int MinSize;

	private readonly Utf16FormatSegment[] segments;

	public string FormatString { get; }

	public Utf16PreparedFormat(string format)
	{
	}

	public string Format(T1 arg1, T2 arg2)
	{
		return null;
	}

	public void FormatTo<TBufferWriter>(ref TBufferWriter sb, T1 arg1, T2 arg2) where TBufferWriter : notnull, IBufferWriter<char>
	{
	}
}
public sealed class Utf16PreparedFormat<T1, T2, T3> where T1 : notnull where T2 : notnull where T3 : notnull
{
	private readonly int MinSize;

	private readonly Utf16FormatSegment[] segments;

	public string FormatString { get; }

	public Utf16PreparedFormat(string format)
	{
	}

	public string Format(T1 arg1, T2 arg2, T3 arg3)
	{
		return null;
	}

	public void FormatTo<TBufferWriter>(ref TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3) where TBufferWriter : notnull, IBufferWriter<char>
	{
	}
}
