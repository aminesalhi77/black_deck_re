namespace Sentry;

internal class SentryPropagationContext
{
	internal DynamicSamplingContext? _dynamicSamplingContext;

	public SentryId TraceId { get; }

	public SpanId SpanId { get; }

	public SpanId? ParentSpanId { get; }

	public DynamicSamplingContext GetOrCreateDynamicSamplingContext(SentryOptions options)
	{
		return null;
	}

	public SentryPropagationContext(SentryPropagationContext? other)
	{
	}
}
