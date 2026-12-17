using Sentry.Extensibility;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity;

public class StartupTracingIntegration : ISdkIntegration
{
	private static ISpan AfterAssembliesSpan;

	private static ISpan SplashScreenSpan;

	private static ISpan FirstSceneLoadSpan;

	private static bool StartupAlreadyCaptured;

	private static bool IntegrationRegistered;

	private static IDiagnosticLogger Logger;

	public void Register(IHub hub, SentryOptions options)
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void AfterAssembliesLoaded()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	public static void BeforeSplashScreen()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void BeforeSceneLoad()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	public static void AfterSceneLoad()
	{
	}
}
