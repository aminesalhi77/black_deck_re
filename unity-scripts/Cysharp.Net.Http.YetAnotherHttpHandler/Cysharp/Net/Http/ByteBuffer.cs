using System;

namespace Cysharp.Net.Http;

internal struct ByteBuffer
{
	public unsafe byte* ptr;

	public int length;

	public int capacity;

	public Span<byte> AsSpan()
	{
		return default;
	}
}
