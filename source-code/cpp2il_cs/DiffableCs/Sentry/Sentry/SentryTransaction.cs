namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryTransaction : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ISpan, Boolean> <>9__122_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ISpan, SentrySpan> <>9__122_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<ISpan, SentrySpan> <>9__122_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, String> <>9__135_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <FromJson>b__135_0(JsonElement j) { }

		[NullableContext(0)]
		internal bool <FromTracerSpans>b__122_0(ISpan s) { }

		[NullableContext(0)]
		internal SentrySpan <FromTracerSpans>b__122_1(ISpan s) { }

		[NullableContext(0)]
		internal SentrySpan <FromTracerSpans>b__122_2(ISpan s) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryRequest> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, SentryContexts> <2>__FromJson; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, SentryUser> <3>__FromJson; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, SdkVersion> <4>__FromJson; //Field offset: 0x20
		[Nullable(0)]
		public static Func<JsonElement, Breadcrumb> <5>__FromJson; //Field offset: 0x28
		[Nullable(0)]
		public static Func<JsonElement, Measurement> <6>__FromJson; //Field offset: 0x30
		[Nullable(0)]
		public static Func<JsonElement, SentrySpan> <7>__FromJson; //Field offset: 0x38

	}

	[CompilerGenerated]
	private SentryId <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private string <Platform>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, Measurement> _measurements; //Field offset: 0x70
	[CompilerGenerated]
	private Nullable<Double> <SampleRate>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0x88
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0x90
	private readonly SentryContexts _contexts; //Field offset: 0x98
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private SdkVersion <Sdk>k__BackingField; //Field offset: 0xB0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<String> _fingerprint; //Field offset: 0xB8
	private List<Breadcrumb> _breadcrumbs; //Field offset: 0xC0
	private Dictionary<String, String> _tags; //Field offset: 0xC8
	private SentrySpan[] _spans; //Field offset: 0xD0
	[Nullable(2)]
	private readonly MetricsSummary _metricsSummary; //Field offset: 0xD8
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfiler <TransactionProfiler>k__BackingField; //Field offset: 0xE8

	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public override SentryContexts Contexts
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 40
	}

	[Nullable(2)]
	public override string Description
	{
		[NullableContext(2)]
		 get { } //Length: 40
		[NullableContext(2)]
		 set { } //Length: 48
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
		internal set { } //Length: 8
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

	public private SentryId EventId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Obsolete("Use Data")]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 40
	}

	public override IReadOnlyList<String> Fingerprint
	{
		 get { } //Length: 152
		 set { } //Length: 8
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

	public override Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 132
	}

	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override string Operation
	{
		 get { } //Length: 40
		private set { } //Length: 48
	}

	public private override Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 44
		private set { } //Length: 56
	}

	[Nullable(2)]
	public override string Platform
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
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
		 set { } //Length: 8
	}

	public internal Nullable<Double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal override SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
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

	public IReadOnlyCollection<SentrySpan> Spans
	{
		 get { } //Length: 8
	}

	public private override DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Nullable<SpanStatus> Status
	{
		 get { } //Length: 40
		private set { } //Length: 44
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
		internal set { } //Length: 8
	}

	public override SentryUser User
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	public SentryTransaction(ITransactionTracer tracer) { }

	private SentryTransaction(string name, TransactionNameSource nameSource) { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public static SentryTransaction FromJson(JsonElement json) { }

	internal static SentrySpan[] FromTracerSpans(ITransactionTracer tracer) { }

	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public override SentryContexts get_Contexts() { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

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

	[CompilerGenerated]
	public SentryId get_EventId() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	public override IReadOnlyList<String> get_Fingerprint() { }

	public override bool get_IsFinished() { }

	public override Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	public override Nullable<SentryLevel> get_Level() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override TransactionNameSource get_NameSource() { }

	public override string get_Operation() { }

	public override Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Platform() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Release() { }

	public override SentryRequest get_Request() { }

	[CompilerGenerated]
	public Nullable<Double> get_SampleRate() { }

	[CompilerGenerated]
	public override SdkVersion get_Sdk() { }

	public override SpanId get_SpanId() { }

	public IReadOnlyCollection<SentrySpan> get_Spans() { }

	[CompilerGenerated]
	public override DateTimeOffset get_StartTimestamp() { }

	public override Nullable<SpanStatus> get_Status() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	public override SentryId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfiler get_TransactionProfiler() { }

	public override SentryUser get_User() { }

	internal void Redact() { }

	[NullableContext(2)]
	private override string Sentry.IEventLike.get_TransactionName() { }

	[NullableContext(2)]
	private override void Sentry.IEventLike.set_TransactionName(string value) { }

	public override void set_Contexts(SentryContexts value) { }

	[NullableContext(2)]
	public void set_Description(string value) { }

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

	[CompilerGenerated]
	private void set_EventId(SentryId value) { }

	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	internal void set_IsSampled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public override void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	private void set_Operation(string value) { }

	private void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Platform(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Release(string value) { }

	public override void set_Request(SentryRequest value) { }

	[CompilerGenerated]
	internal void set_SampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	internal void set_Sdk(SdkVersion value) { }

	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	private void set_StartTimestamp(DateTimeOffset value) { }

	private void set_Status(Nullable<SpanStatus> value) { }

	private void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_TransactionProfiler(ITransactionProfiler value) { }

	public override void set_User(SentryUser value) { }

	public override void SetData(string key, object value) { }

	[Obsolete("Use SetData")]
	public override void SetExtra(string key, object value) { }

	public override void SetTag(string key, string value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

