using System.Collections.Generic;

namespace Sentry;

internal class DynamicSamplingContext
{
	public static readonly DynamicSamplingContext Empty;

	public IReadOnlyDictionary<string, string> Items { get; }

	private DynamicSamplingContext(IReadOnlyDictionary<string, string> items)
	{
	}

	private DynamicSamplingContext(SentryId traceId, string publicKey, bool? sampled, double? sampleRate = null, double? sampleRand = null, string? release = null, string? environment = null, string? transactionName = null)
	{
	}

	public static DynamicSamplingContext CreateFromTransaction(TransactionTracer transaction, SentryOptions options)
	{
		return null;
	}

	public static DynamicSamplingContext CreateFromPropagationContext(SentryPropagationContext propagationContext, SentryOptions options)
	{
		return null;
	}
}
