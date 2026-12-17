namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class UnityLogger : IDiagnosticLogger
{
	public const string LogTag = "Sentry"; //Field offset: 0x0
	private readonly SentryOptions _sentryOptions; //Field offset: 0x10
	private readonly ILogger _logger; //Field offset: 0x18

	public UnityLogger(SentryUnityOptions sentryUnityOptions) { }

	internal UnityLogger(SentryOptions sentryOptions, ILogger logger = null) { }

	internal static LogType GetUnityLogType(SentryLevel logLevel) { }

	public override bool IsEnabled(SentryLevel level) { }

	[NullableContext(2)]
	public override void Log(SentryLevel logLevel, string message, Exception exception = null, Object[] args) { }

	public virtual string ToString() { }

}

