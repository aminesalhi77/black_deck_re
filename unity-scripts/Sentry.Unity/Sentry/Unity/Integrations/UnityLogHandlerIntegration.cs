using System;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations;

internal sealed class UnityLogHandlerIntegration : ISdkIntegration, ILogHandler
{
	private readonly IApplication _application;

	private IHub? _hub;

	private SentryUnityOptions? _sentryOptions;

	private ILogHandler _unityLogHandler;

	public UnityLogHandlerIntegration(SentryUnityOptions options, IApplication? application = null)
	{
	}

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}

	public void LogException(Exception exception, UnityEngine.Object context)
	{
	}

	internal void CaptureException(Exception exception, UnityEngine.Object? context)
	{
	}

	public void LogFormat(LogType logType, UnityEngine.Object? context, string format, params object[] args)
	{
	}

	private void OnQuitting()
	{
	}
}
