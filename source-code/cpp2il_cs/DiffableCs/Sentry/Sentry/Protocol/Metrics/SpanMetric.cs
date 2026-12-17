namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class SpanMetric : IEquatable<SpanMetric>
{
	[CompilerGenerated]
	private readonly MetricType <MetricType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MeasurementUnit <Unit>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IDictionary<String, String> <Tags>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private double <Min>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private double <Max>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private double <Sum>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private double <Count>k__BackingField; //Field offset: 0x50

	public double Count
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 108
	}

	public string ExportKey
	{
		 get { } //Length: 164
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public double Max
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MetricType MetricType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public double Min
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public double Sum
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public IDictionary<String, String> Tags
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MeasurementUnit Unit
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SpanMetric other) { }

	[CompilerGenerated]
	public double get_Count() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	public string get_ExportKey() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public double get_Max() { }

	[CompilerGenerated]
	public MetricType get_MetricType() { }

	[CompilerGenerated]
	public double get_Min() { }

	[CompilerGenerated]
	public double get_Sum() { }

	[CompilerGenerated]
	public IDictionary<String, String> get_Tags() { }

	[CompilerGenerated]
	public MeasurementUnit get_Unit() { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

