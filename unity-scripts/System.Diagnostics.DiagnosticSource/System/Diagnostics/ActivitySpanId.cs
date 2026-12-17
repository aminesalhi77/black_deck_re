using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

public readonly struct ActivitySpanId : IEquatable<ActivitySpanId>
{
	private readonly string _hexString = null;

	internal ActivitySpanId(string hexString)
	{
	}

	public static ActivitySpanId CreateRandom()
	{
		return default;
	}

	public static ActivitySpanId CreateFromString(ReadOnlySpan<char> idData)
	{
		return default;
	}

	public string ToHexString()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool operator !=(ActivitySpanId spanId1, ActivitySpanId spandId2)
	{
		return false;
	}

	public bool Equals(ActivitySpanId spanId)
	{
		return false;
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
