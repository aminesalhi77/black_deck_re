namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(2)]
internal class UnityApplicationLoggingIntegration : ISdkIntegration
{
	[Nullable(1)]
	private readonly IApplication _application; //Field offset: 0x10
	private ErrorTimeDebounce _errorTimeDebounce; //Field offset: 0x18
	private LogTimeDebounce _logTimeDebounce; //Field offset: 0x20
	private WarningTimeDebounce _warningTimeDebounce; //Field offset: 0x28
	private IHub _hub; //Field offset: 0x30
	private SentryUnityOptions _options; //Field offset: 0x38

	internal UnityApplicationLoggingIntegration(IApplication application = null) { }

	[NullableContext(1)]
	internal void OnLogMessageReceived(string message, string stacktrace, LogType logType) { }

	private void OnQuitting() { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions sentryOptions) { }

	private static BreadcrumbLevel ToBreadcrumbLevel(LogType logType) { }

}

