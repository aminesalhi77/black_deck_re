namespace Sentry.PlatformAbstractions;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SentryRuntimeExtensions
{

	[Extension]
	internal static bool IsBrowserWasm(SentryRuntime runtime) { }

	[Extension]
	public static bool IsMono(SentryRuntime runtime) { }

	[Extension]
	private static bool StartsWith(SentryRuntime runtime, string runtimeName) { }

}

