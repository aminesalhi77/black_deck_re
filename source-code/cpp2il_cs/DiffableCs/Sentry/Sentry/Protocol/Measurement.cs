namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public sealed class Measurement : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MeasurementUnit <Unit>k__BackingField; //Field offset: 0x18

	public MeasurementUnit Unit
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public object Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private Measurement(object value, MeasurementUnit unit) { }

	public static Measurement FromJson(JsonElement json) { }

	[CompilerGenerated]
	public MeasurementUnit get_Unit() { }

	[CompilerGenerated]
	public object get_Value() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

