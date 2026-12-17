namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class NoOpSpan : ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra
{
	[CompilerGenerated]
	private static readonly ISpan <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 88
	}

	[Nullable(2)]
	public override string Description
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 4
	}

	public override Nullable<DateTimeOffset> EndTimestamp
	{
		 get { } //Length: 12
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 88
	}

	public override bool IsFinished
	{
		 get { } //Length: 8
	}

	public override Nullable<Boolean> IsSampled
	{
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 88
	}

	public override string Operation
	{
		 get { } //Length: 72
	}

	public override Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 136
	}

	public override SpanId SpanId
	{
		 get { } //Length: 88
	}

	public override DateTimeOffset StartTimestamp
	{
		 get { } //Length: 12
	}

	public override Nullable<SpanStatus> Status
	{
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 88
	}

	public override SentryId TraceId
	{
		 get { } //Length: 72
	}

	private static NoOpSpan() { }

	protected NoOpSpan() { }

	public override void Finish(SpanStatus status) { }

	public override void Finish() { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

	[NullableContext(2)]
	public override string get_Description() { }

	public override Nullable<DateTimeOffset> get_EndTimestamp() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	public override bool get_IsFinished() { }

	public override Nullable<Boolean> get_IsSampled() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	public override string get_Operation() { }

	public override Nullable<SpanId> get_ParentSpanId() { }

	public override SpanId get_SpanId() { }

	public override DateTimeOffset get_StartTimestamp() { }

	public override Nullable<SpanStatus> get_Status() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	public override SentryId get_TraceId() { }

	[NullableContext(2)]
	public override void set_Description(string value) { }

	public override void SetExtra(string key, object value) { }

	public override void SetTag(string key, string value) { }

	public override ISpan StartChild(string operation) { }

}

