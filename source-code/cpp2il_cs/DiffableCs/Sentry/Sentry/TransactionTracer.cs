namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class TransactionTracer : IBaseTracer, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan
{
	[Nullable(0)]
	private class LastActiveSpanTracker
	{
		private readonly object _lock; //Field offset: 0x10
		private readonly Lazy<Stack`1<ISpan>> _trackedSpans; //Field offset: 0x18

		private Stack<ISpan> TrackedSpans
		{
			private get { } //Length: 80
		}

		public LastActiveSpanTracker() { }

		public void Clear() { }

		private Stack<ISpan> get_TrackedSpans() { }

		[NullableContext(2)]
		public ISpan PeekActive() { }

		public void Push(ISpan span) { }

	}

	private readonly IHub _hub; //Field offset: 0x10
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x18
	[Nullable(2)]
	private readonly Timer _idleTimer; //Field offset: 0x20
	private long _cancelIdleTimeout; //Field offset: 0x28
	private readonly SentryStopwatch _stopwatch; //Field offset: 0x30
	private readonly Instrumenter _instrumenter; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(2)]
	private string <Platform>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<Double> <SampleRate>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<Double> <SampleRand>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0xD8
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0xE0
	private readonly SentryContexts _contexts; //Field offset: 0xE8
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0xF0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private SdkVersion <Sdk>k__BackingField; //Field offset: 0x100
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<String> _fingerprint; //Field offset: 0x108
	private readonly ConcurrentBag<Breadcrumb> _breadcrumbs; //Field offset: 0x110
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly ConcurrentDictionary<String, Object> _data; //Field offset: 0x118
	private readonly ConcurrentDictionary<String, String> _tags; //Field offset: 0x120
	private ConcurrentBag<ISpan> _spans; //Field offset: 0x128
	private readonly ConcurrentDictionary<String, Measurement> _measurements; //Field offset: 0x130
	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary; //Field offset: 0x138
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfiler <TransactionProfiler>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private bool <IsSentryRequest>k__BackingField; //Field offset: 0x150
	private readonly LastActiveSpanTracker _activeSpanTracker; //Field offset: 0x158

	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public override SentryContexts Contexts
	{
		 get { } //Length: 8
	}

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

	[Nullable(2)]
	public override string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(2)]
	internal DynamicSamplingContext DynamicSamplingContext
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 16
	}

	public internal override Nullable<DateTimeOffset> EndTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[Nullable(2)]
	public override string Environment
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Obsolete("Use Data")]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> Fingerprint
	{
		 get { } //Length: 152
		 set { } //Length: 16
	}

	internal bool HasMetrics
	{
		internal get { } //Length: 80
	}

	public override bool IsFinished
	{
		 get { } //Length: 68
	}

	public internal override Nullable<Boolean> IsSampled
	{
		 get { } //Length: 40
		internal set { } //Length: 232
	}

	internal bool IsSentryRequest
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public override Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 8
	}

	internal MetricsSummaryAggregator MetricsSummary
	{
		internal get { } //Length: 80
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string Operation
	{
		 get { } //Length: 40
		 set { } //Length: 48
	}

	[Nullable(2)]
	internal string Origin
	{
		[NullableContext(2)]
		internal set { } //Length: 48
	}

	public override Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[Nullable(2)]
	public override string Platform
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public override SentryRequest Request
	{
		 get { } //Length: 112
	}

	internal Nullable<Double> SampleRand
	{
		[CompilerGenerated]
		internal get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal Nullable<Double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public override SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private override bool Sentry.IBaseTracer.IsOtelInstrumenter
	{
		private get { } //Length: 16
	}

	[Nullable(2)]
	private override string Sentry.IEventLike.TransactionName
	{
		[NullableContext(2)]
		private get { } //Length: 8
		[NullableContext(2)]
		private set { } //Length: 104
	}

	public private override SpanId SpanId
	{
		 get { } //Length: 40
		private set { } //Length: 44
	}

	public override IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 8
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
		 get { } //Length: 40
		 set { } //Length: 44
	}

	public override IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 8
	}

	public private override SentryId TraceId
	{
		 get { } //Length: 44
		private set { } //Length: 56
	}

	[Nullable(2)]
	internal ITransactionProfiler TransactionProfiler
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 16
	}

	public override SentryUser User
	{
		 get { } //Length: 112
	}

	public TransactionTracer(IHub hub, ITransactionContext context) { }

	internal TransactionTracer(IHub hub, ITransactionContext context, Nullable<TimeSpan> idleTimeout = null) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private void <.ctor>b__139_0(object state) { }

	[CompilerGenerated]
	private void <Finish>b__152_0(Scope scope) { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	private void AddChildSpan(SpanTracer span) { }

	public override void Finish(SpanStatus status) { }

	public override void Finish() { }

	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public override SentryContexts get_Contexts() { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Description() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Distribution() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal DynamicSamplingContext get_DynamicSamplingContext() { }

	[CompilerGenerated]
	public override Nullable<DateTimeOffset> get_EndTimestamp() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Environment() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	public override IReadOnlyList<String> get_Fingerprint() { }

	internal bool get_HasMetrics() { }

	public override bool get_IsFinished() { }

	public override Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	internal bool get_IsSentryRequest() { }

	[CompilerGenerated]
	public override Nullable<SentryLevel> get_Level() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	internal MetricsSummaryAggregator get_MetricsSummary() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override TransactionNameSource get_NameSource() { }

	public override string get_Operation() { }

	[CompilerGenerated]
	public override Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Platform() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Release() { }

	public override SentryRequest get_Request() { }

	[CompilerGenerated]
	internal Nullable<Double> get_SampleRand() { }

	[CompilerGenerated]
	public Nullable<Double> get_SampleRate() { }

	[CompilerGenerated]
	public override SdkVersion get_Sdk() { }

	public override SpanId get_SpanId() { }

	public override IReadOnlyCollection<ISpan> get_Spans() { }

	[CompilerGenerated]
	public override DateTimeOffset get_StartTimestamp() { }

	public override Nullable<SpanStatus> get_Status() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	public override SentryId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfiler get_TransactionProfiler() { }

	public override SentryUser get_User() { }

	[NullableContext(2)]
	public override ISpan GetLastActiveSpan() { }

	private void ReleaseSpans() { }

	private override bool Sentry.IBaseTracer.get_IsOtelInstrumenter() { }

	[NullableContext(2)]
	private override string Sentry.IEventLike.get_TransactionName() { }

	[NullableContext(2)]
	private override void Sentry.IEventLike.set_TransactionName(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Description(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Distribution(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_DynamicSamplingContext(DynamicSamplingContext value) { }

	[CompilerGenerated]
	internal void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Environment(string value) { }

	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	internal void set_IsSampled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public override void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	public override void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NameSource(TransactionNameSource value) { }

	public override void set_Operation(string value) { }

	[NullableContext(2)]
	internal void set_Origin(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Release(string value) { }

	[CompilerGenerated]
	internal void set_SampleRand(Nullable<Double> value) { }

	[CompilerGenerated]
	internal void set_SampleRate(Nullable<Double> value) { }

	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	internal void set_StartTimestamp(DateTimeOffset value) { }

	public override void set_Status(Nullable<SpanStatus> value) { }

	private void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_TransactionProfiler(ITransactionProfiler value) { }

	[Obsolete("Use SetData")]
	public override void SetExtra(string key, object value) { }

	public override void SetTag(string key, string value) { }

	public override ISpan StartChild(string operation) { }

	internal ISpan StartChild(Nullable<SpanId> spanId, SpanId parentSpanId, string operation, Instrumenter instrumenter = 0) { }

}

