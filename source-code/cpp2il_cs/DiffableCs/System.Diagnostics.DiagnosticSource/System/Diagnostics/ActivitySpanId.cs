namespace System.Diagnostics;

[IsReadOnly]
public struct ActivitySpanId : IEquatable<ActivitySpanId>
{
	private readonly string _hexString; //Field offset: 0x0

	internal ActivitySpanId(string hexString) { }

	public static ActivitySpanId CreateFromString(ReadOnlySpan<Char> idData) { }

	public static ActivitySpanId CreateRandom() { }

	public override bool Equals(ActivitySpanId spanId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Inequality(ActivitySpanId spanId1, ActivitySpanId spandId2) { }

	[NullableContext(1)]
	public string ToHexString() { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

