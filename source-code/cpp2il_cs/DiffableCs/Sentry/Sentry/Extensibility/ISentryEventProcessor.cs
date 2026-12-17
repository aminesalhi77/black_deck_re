namespace Sentry.Extensibility;

[NullableContext(1)]
public interface ISentryEventProcessor
{

	public SentryEvent Process(SentryEvent event) { }

}

