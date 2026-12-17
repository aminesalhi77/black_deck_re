using System.Buffers;

namespace Cysharp.Text;

public sealed class Utf8PreparedFormat<T1> where T1 : notnull
{
	private readonly string FormatString;

	private readonly int MinSize;

	private readonly Utf8FormatSegment[] segments;

	private readonly byte[] utf8PreEncodedbuffer;

	public Utf8PreparedFormat(string format)
	{
	}

	public string Format(T1 arg1)
	{
		return null;
	}

	public void FormatTo<TBufferWriter>(ref TBufferWriter sb, T1 arg1) where TBufferWriter : notnull, IBufferWriter<byte>
	{
	}
}
public sealed class Utf8PreparedFormat<T1, T2> where T1 : notnull where T2 : notnull
{
	private readonly string FormatString;

	private readonly int MinSize;

	private readonly Utf8FormatSegment[] segments;

	private readonly byte[] utf8PreEncodedbuffer;

	public Utf8PreparedFormat(string format)
	{
	}

	public string Format(T1 arg1, T2 arg2)
	{
		return null;
	}

	public void FormatTo<TBufferWriter>(ref TBufferWriter sb, T1 arg1, T2 arg2) where TBufferWriter : notnull, IBufferWriter<byte>
	{
	}
}
