namespace Sentry.Infrastructure;

[Nullable(0)]
[NullableContext(1)]
public abstract class DiagnosticLogger : IDiagnosticLogger
{
	private readonly SentryLevel _minimalLevel; //Field offset: 0x10

	protected DiagnosticLogger(SentryLevel minimalLevel) { }

	public override bool IsEnabled(SentryLevel level) { }

	public override void Log(SentryLevel logLevel, string message, Exception exception = null, Object[] args) { }

	protected abstract void LogMessage(string message) { }

	private static string ScrubNewlines(string s) { }

}

