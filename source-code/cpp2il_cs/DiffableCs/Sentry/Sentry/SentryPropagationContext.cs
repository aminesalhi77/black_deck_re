namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
internal class SentryPropagationContext
{
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x28
	internal DynamicSamplingContext _dynamicSamplingContext; //Field offset: 0x38

	public Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public SentryPropagationContext(SentryPropagationContext other) { }

	[CompilerGenerated]
	public Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public SpanId get_SpanId() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[NullableContext(1)]
	public DynamicSamplingContext GetOrCreateDynamicSamplingContext(SentryOptions options) { }

}

