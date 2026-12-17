namespace Sentry.Extensibility;

public interface ISentryEventProcessorWithHint : ISentryEventProcessor
{

	[NullableContext(1)]
	public SentryEvent Process(SentryEvent event, SentryHint hint) { }

}

