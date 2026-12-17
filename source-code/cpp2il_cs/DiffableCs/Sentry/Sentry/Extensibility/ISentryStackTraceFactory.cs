namespace Sentry.Extensibility;

[NullableContext(2)]
public interface ISentryStackTraceFactory
{

	public SentryStackTrace Create(Exception exception = null) { }

}

