using Sentry.Protocol;

namespace Sentry;

public class TransactionContext : SpanContext, ITransactionContext, ITraceContext
{
	private readonly bool? IsParentSampled;

	public string Name { get; set; }

	public TransactionNameSource NameSource { get; set; }

	public TransactionContext(string name, string operation, SpanId? spanId = null, SpanId? parentSpanId = null, SentryId? traceId = null, string? description = "", SpanStatus? status = null, bool? isSampled = null, bool? isParentSampled = null, TransactionNameSource nameSource = TransactionNameSource.Custom)
		: base(null)
	{
	}
}
