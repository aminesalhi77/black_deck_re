namespace Cysharp.Net.Http;

internal struct ByteBuffer
{
	public Byte* ptr; //Field offset: 0x0
	public int length; //Field offset: 0x8
	public int capacity; //Field offset: 0xC

	public Span<Byte> AsSpan() { }

}

