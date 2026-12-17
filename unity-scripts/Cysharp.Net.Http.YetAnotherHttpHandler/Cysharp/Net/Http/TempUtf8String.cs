using System;

namespace Cysharp.Net.Http;

internal readonly ref struct TempUtf8String
{
	private readonly byte[]? _buffer = null;

	private readonly ReadOnlySpan<byte> _span = default;

	public ReadOnlySpan<byte> Span => default;

	public TempUtf8String(string s)
	{
	}

	public TempUtf8String(ReadOnlySpan<byte> s)
	{
	}

	public void Dispose()
	{
	}
}
