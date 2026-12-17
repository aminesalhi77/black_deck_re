using System.ComponentModel;

namespace Sentry.PlatformAbstractions;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SentryRuntimeExtensions
{
	public static bool IsMono(this SentryRuntime runtime)
	{
		return false;
	}

	internal static bool IsBrowserWasm(this SentryRuntime runtime)
	{
		return false;
	}

	private static bool StartsWith(this SentryRuntime? runtime, string runtimeName)
	{
		return false;
	}
}
