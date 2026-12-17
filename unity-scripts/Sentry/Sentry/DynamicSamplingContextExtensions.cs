namespace Sentry;

internal static class DynamicSamplingContextExtensions
{
	public static DynamicSamplingContext CreateDynamicSamplingContext(this TransactionTracer transaction, SentryOptions options)
	{
		return null;
	}

	public static DynamicSamplingContext CreateDynamicSamplingContext(this SentryPropagationContext propagationContext, SentryOptions options)
	{
		return null;
	}
}
