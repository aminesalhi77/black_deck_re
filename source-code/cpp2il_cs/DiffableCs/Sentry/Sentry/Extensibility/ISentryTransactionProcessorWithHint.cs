namespace Sentry.Extensibility;

public interface ISentryTransactionProcessorWithHint : ISentryTransactionProcessor
{

	[NullableContext(1)]
	public SentryTransaction Process(SentryTransaction transaction, SentryHint hint) { }

}

