using System;

namespace Sentry;

public readonly struct MeasurementUnit : IEquatable<MeasurementUnit>
{
	public enum Duration
	{
		Nanosecond = 0,
		Microsecond = 1,
		Millisecond = 2,
		Second = 3,
		Minute = 4,
		Hour = 5,
		Day = 6,
		Week = 7
	}

	public enum Fraction
	{
		Ratio = 0,
		Percent = 1
	}

	public enum Information
	{
		Bit = 0,
		Byte = 1,
		Kilobyte = 2,
		Kibibyte = 3,
		Megabyte = 4,
		Mebibyte = 5,
		Gigabyte = 6,
		Gibibyte = 7,
		Terabyte = 8,
		Tebibyte = 9,
		Petabyte = 10,
		Pebibyte = 11,
		Exabyte = 12,
		Exbibyte = 13
	}

	private readonly Enum? _unit = null;

	private readonly string? _name = null;

	public static MeasurementUnit None;

	private MeasurementUnit(Enum unit)
	{
	}

	private MeasurementUnit(string name)
	{
	}

	public static MeasurementUnit Custom(string name)
	{
		return default;
	}

	internal static MeasurementUnit Parse(string? name)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public bool Equals(MeasurementUnit other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static implicit operator MeasurementUnit(Duration unit)
	{
		return default;
	}

	public static implicit operator MeasurementUnit(Fraction unit)
	{
		return default;
	}

	public static implicit operator MeasurementUnit(Information unit)
	{
		return default;
	}
}
