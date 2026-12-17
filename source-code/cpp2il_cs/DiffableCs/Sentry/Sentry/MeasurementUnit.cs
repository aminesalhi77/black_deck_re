namespace Sentry;

[IsReadOnly]
public struct MeasurementUnit : IEquatable<MeasurementUnit>
{
	internal enum Duration
	{
		Nanosecond = 0,
		Microsecond = 1,
		Millisecond = 2,
		Second = 3,
		Minute = 4,
		Hour = 5,
		Day = 6,
		Week = 7,
	}

	internal enum Fraction
	{
		Ratio = 0,
		Percent = 1,
	}

	internal enum Information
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
		Exbibyte = 13,
	}

	public static MeasurementUnit None; //Field offset: 0x0
	[Nullable(2)]
	private readonly Enum _unit; //Field offset: 0x0
	[Nullable(2)]
	private readonly string _name; //Field offset: 0x8

	private static MeasurementUnit() { }

	[NullableContext(1)]
	private MeasurementUnit(Enum unit) { }

	[NullableContext(1)]
	private MeasurementUnit(string name) { }

	[NullableContext(1)]
	public static MeasurementUnit Custom(string name) { }

	public override bool Equals(MeasurementUnit other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static MeasurementUnit op_Implicit(Duration unit) { }

	public static MeasurementUnit op_Implicit(Fraction unit) { }

	public static MeasurementUnit op_Implicit(Information unit) { }

	[NullableContext(2)]
	internal static MeasurementUnit Parse(string name) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

