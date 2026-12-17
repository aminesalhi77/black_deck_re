namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnityLogHandlerIntegration : ISdkIntegration, ILogHandler
{
	private readonly IApplication _application; //Field offset: 0x10
	[Nullable(2)]
	private IHub _hub; //Field offset: 0x18
	[Nullable(2)]
	private SentryUnityOptions _sentryOptions; //Field offset: 0x20
	private ILogHandler _unityLogHandler; //Field offset: 0x28

	public UnityLogHandlerIntegration(SentryUnityOptions options, IApplication application = null) { }

	internal void CaptureException(Exception exception, object context) { }

	public override void LogException(Exception exception, object context) { }

	public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

	private void OnQuitting() { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

