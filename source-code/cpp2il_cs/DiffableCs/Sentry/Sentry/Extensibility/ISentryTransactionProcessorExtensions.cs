namespace Sentry.Extensibility;

[Extension]
internal static class ISentryTransactionProcessorExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static SentryTransaction DoProcessTransaction(ISentryTransactionProcessor processor, SentryTransaction transaction, SentryHint hint) { }

}

