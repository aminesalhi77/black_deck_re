using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations;

internal class UnityApplicationLoggingIntegration : ISdkIntegration
{
	private readonly IApplication _application;

	private ErrorTimeDebounce? _errorTimeDebounce;

	private LogTimeDebounce? _logTimeDebounce;

	private WarningTimeDebounce? _warningTimeDebounce;

	private IHub? _hub;

	private SentryUnityOptions? _options;

	internal UnityApplicationLoggingIntegration(IApplication? application = null)
	{
	}

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}

	internal void OnLogMessageReceived(string message, string stacktrace, LogType logType)
	{
	}

	private void OnQuitting()
	{
	}

	private static BreadcrumbLevel ToBreadcrumbLevel(LogType logType)
	{
		return BreadcrumbLevel.Info;
	}
}
