namespace Sentry.Extensibility;

[NullableContext(1)]
public interface IDiagnosticLogger
{

	public bool IsEnabled(SentryLevel level) { }

	public void Log(SentryLevel logLevel, string message, Exception exception = null, Object[] args) { }

}

