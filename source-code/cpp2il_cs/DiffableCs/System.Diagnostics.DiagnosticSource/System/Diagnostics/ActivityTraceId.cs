namespace System.Diagnostics;

[IsReadOnly]
public struct ActivityTraceId : IEquatable<ActivityTraceId>
{
	private readonly string _hexString; //Field offset: 0x0

	internal ActivityTraceId(string hexString) { }

	public static ActivityTraceId CreateFromBytes(ReadOnlySpan<Byte> idData) { }

	public static ActivityTraceId CreateFromString(ReadOnlySpan<Char> idData) { }

	public static ActivityTraceId CreateRandom() { }

	public override bool Equals(ActivityTraceId traceId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	internal static byte HexByteFromChars(char char1, char char2) { }

	internal static bool IsLowerCaseHexAndNotAllZeros(ReadOnlySpan<Char> idData) { }

	internal static void SetToRandomBytes(Span<Byte> outBytes) { }

	[NullableContext(1)]
	public string ToHexString() { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

