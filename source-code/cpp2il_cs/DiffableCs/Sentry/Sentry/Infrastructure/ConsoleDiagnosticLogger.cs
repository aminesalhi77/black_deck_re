namespace Sentry.Infrastructure;

public class ConsoleDiagnosticLogger : DiagnosticLogger
{

	public ConsoleDiagnosticLogger(SentryLevel minimalLevel) { }

	[NullableContext(1)]
	protected virtual void LogMessage(string message) { }

}

