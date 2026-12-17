namespace System.Buffers;

public readonly struct StandardFormat : IEquatable<StandardFormat>
{
	private readonly byte _format = 0;

	private readonly byte _precision = 0;

	public char Symbol => '\0';

	public byte Precision => 0;

	public bool HasPrecision => false;

	public bool IsDefault => false;

	public StandardFormat(char symbol, byte precision = byte.MaxValue)
	{
	}

	public static implicit operator StandardFormat(char symbol)
	{
		return default;
	}

	public static StandardFormat Parse(ReadOnlySpan<char> format)
	{
		return default;
	}

	private static bool ParseHelper(ReadOnlySpan<char> format, out StandardFormat standardFormat, bool throws = false)
	{
		standardFormat = default;
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public bool Equals(StandardFormat other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	internal int Format(Span<char> destination)
	{
		return 0;
	}

	public static bool operator !=(StandardFormat left, StandardFormat right)
	{
		return false;
	}
}
