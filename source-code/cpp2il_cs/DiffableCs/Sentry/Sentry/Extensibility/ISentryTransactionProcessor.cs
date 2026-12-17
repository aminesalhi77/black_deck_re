namespace Sentry.Extensibility;

[NullableContext(1)]
public interface ISentryTransactionProcessor
{

	public SentryTransaction Process(SentryTransaction transaction) { }

}

