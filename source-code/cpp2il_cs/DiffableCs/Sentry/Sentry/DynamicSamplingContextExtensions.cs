namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class DynamicSamplingContextExtensions
{

	[Extension]
	public static DynamicSamplingContext CreateDynamicSamplingContext(TransactionTracer transaction, SentryOptions options) { }

	[Extension]
	public static DynamicSamplingContext CreateDynamicSamplingContext(SentryPropagationContext propagationContext, SentryOptions options) { }

}

