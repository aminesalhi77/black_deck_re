namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentrySpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SpanId> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, Measurement> <2>__FromJson; //Field offset: 0x10

	}

	[CompilerGenerated]
	private SpanId <SpanId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SentryId <TraceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, Measurement> _measurements; //Field offset: 0x60
	[CompilerGenerated]
	private string <Operation>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<Boolean> <IsSampled>k__BackingField; //Field offset: 0x80
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> _tags; //Field offset: 0x88
	[Nullable(2)]
	private readonly MetricsSummary _metricsSummary; //Field offset: 0x90
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Dictionary<String, Object> _data; //Field offset: 0x98

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 132
	}

	[Nullable(2)]
	public override string Description
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public private override Nullable<DateTimeOffset> EndTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Obsolete("Use SetData")]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 4
	}

	public override bool IsFinished
	{
		 get { } //Length: 68
	}

	public internal override Nullable<Boolean> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 132
	}

	public override string Operation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private override Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override Nullable<SpanStatus> Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 132
	}

	public private override SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SentrySpan(ISpan tracer) { }

	public SentrySpan(Nullable<SpanId> parentSpanId, string operation) { }

	public static SentrySpan FromJson(JsonElement json) { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Description() { }

	[CompilerGenerated]
	public override Nullable<DateTimeOffset> get_EndTimestamp() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	public override bool get_IsFinished() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsSampled() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	[CompilerGenerated]
	public override string get_Operation() { }

	[CompilerGenerated]
	public override Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public override SpanId get_SpanId() { }

	[CompilerGenerated]
	public override DateTimeOffset get_StartTimestamp() { }

	[CompilerGenerated]
	public override Nullable<SpanStatus> get_Status() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	[CompilerGenerated]
	public override SentryId get_TraceId() { }

	internal void Redact() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Description(string value) { }

	[CompilerGenerated]
	private void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	internal void set_IsSampled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Operation(string value) { }

	[CompilerGenerated]
	private void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	private void set_StartTimestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_Status(Nullable<SpanStatus> value) { }

	[CompilerGenerated]
	private void set_TraceId(SentryId value) { }

	public override void SetData(string key, object value) { }

	[Obsolete("Use Data")]
	public override void SetExtra(string key, object value) { }

	public override void SetTag(string key, string value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

