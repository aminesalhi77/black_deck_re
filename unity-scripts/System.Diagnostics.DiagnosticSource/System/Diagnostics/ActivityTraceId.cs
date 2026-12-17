using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

public readonly struct ActivityTraceId : IEquatable<ActivityTraceId>
{
	private readonly string _hexString = null;

	internal ActivityTraceId(string hexString)
	{
	}

	public static ActivityTraceId CreateRandom()
	{
		return default;
	}

	public static ActivityTraceId CreateFromBytes(ReadOnlySpan<byte> idData)
	{
		return default;
	}

	public static ActivityTraceId CreateFromString(ReadOnlySpan<char> idData)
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

	public bool Equals(ActivityTraceId traceId)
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

	internal static void SetToRandomBytes(Span<byte> outBytes)
	{
	}

	internal static byte HexByteFromChars(char char1, char char2)
	{
		return 0;
	}

	internal static bool IsLowerCaseHexAndNotAllZeros(ReadOnlySpan<char> idData)
	{
		return false;
	}
}
