namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SpanTracer : IBaseTracer, ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra
{
	private readonly IHub _hub; //Field offset: 0x10
	private readonly SentryStopwatch _stopwatch; //Field offset: 0x18
	private readonly Instrumenter _instrumenter; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TransactionTracer <Transaction>k__BackingField; //Field offset: 0x38
	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary; //Field offset: 0x40
	[CompilerGenerated]
	private SpanId <SpanId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, Measurement> <InternalMeasurements>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <Operation>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <IsSentryRequest>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<Boolean> <IsSampled>k__BackingField; //Field offset: 0xB9
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private ConcurrentDictionary<String, String> <InternalTags>k__BackingField; //Field offset: 0xC0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly ConcurrentDictionary<String, Object> _data; //Field offset: 0xC8
	[CompilerGenerated]
	[Nullable(2)]
	private Func<Boolean> <IsFiltered>k__BackingField; //Field offset: 0xD0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 8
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

	public internal override Nullable<DateTimeOffset> EndTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 8
	}

	internal bool HasMetrics
	{
		internal get { } //Length: 80
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, Measurement> InternalMeasurements
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal ConcurrentDictionary<String, String> InternalTags
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(2)]
	internal Func<Boolean> IsFiltered
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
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

	internal bool IsSentryRequest
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 132
	}

	internal MetricsSummaryAggregator MetricsSummary
	{
		internal get { } //Length: 80
	}

	public override string Operation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public internal override Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	private override bool Sentry.IBaseTracer.IsOtelInstrumenter
	{
		private get { } //Length: 16
	}

	public internal override SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal override DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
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

	public override SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	internal TransactionTracer Transaction
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal SpanTracer(IHub hub, TransactionTracer transaction, SpanId spanId, Nullable<SpanId> parentSpanId, SentryId traceId, string operation, Instrumenter instrumenter = 0) { }

	public override void Finish(SpanStatus status) { }

	public override void Finish() { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Description() { }

	[CompilerGenerated]
	public override Nullable<DateTimeOffset> get_EndTimestamp() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	internal bool get_HasMetrics() { }

	[CompilerGenerated]
	internal Dictionary<String, Measurement> get_InternalMeasurements() { }

	[CompilerGenerated]
	internal ConcurrentDictionary<String, String> get_InternalTags() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal Func<Boolean> get_IsFiltered() { }

	public override bool get_IsFinished() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	internal bool get_IsSentryRequest() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	internal MetricsSummaryAggregator get_MetricsSummary() { }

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

	[CompilerGenerated]
	internal TransactionTracer get_Transaction() { }

	private override bool Sentry.IBaseTracer.get_IsOtelInstrumenter() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Description(string value) { }

	[CompilerGenerated]
	internal void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	private void set_InternalMeasurements(Dictionary<String, Measurement> value) { }

	[CompilerGenerated]
	private void set_InternalTags(ConcurrentDictionary<String, String> value) { }

	[CompilerGenerated]
	internal void set_IsSampled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public override void set_Operation(string value) { }

	[CompilerGenerated]
	internal void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	internal void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	internal void set_StartTimestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public override void set_Status(Nullable<SpanStatus> value) { }

	public override void SetData(string key, object value) { }

	public override void SetExtra(string key, object value) { }

	public override void SetTag(string key, string value) { }

	public override ISpan StartChild(string operation) { }

}

