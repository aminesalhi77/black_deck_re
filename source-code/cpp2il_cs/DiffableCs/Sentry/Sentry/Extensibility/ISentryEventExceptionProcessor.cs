namespace Sentry.Extensibility;

[NullableContext(1)]
public interface ISentryEventExceptionProcessor
{

	public void Process(Exception exception, SentryEvent sentryEvent) { }

}

