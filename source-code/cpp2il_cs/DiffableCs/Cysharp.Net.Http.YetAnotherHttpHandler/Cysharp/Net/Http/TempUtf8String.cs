namespace Cysharp.Net.Http;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct TempUtf8String
{
	[Nullable(2)]
	private readonly Byte[] _buffer; //Field offset: 0x0
	private readonly ReadOnlySpan<Byte> _span; //Field offset: 0x8

	public ReadOnlySpan<Byte> Span
	{
		 get { } //Length: 12
	}

	[NullableContext(1)]
	public TempUtf8String(string s) { }

	public TempUtf8String(ReadOnlySpan<Byte> s) { }

	public void Dispose() { }

	public ReadOnlySpan<Byte> get_Span() { }

}

