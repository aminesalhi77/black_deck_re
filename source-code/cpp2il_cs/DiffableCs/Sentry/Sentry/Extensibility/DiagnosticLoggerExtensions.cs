namespace Sentry.Extensibility;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class DiagnosticLoggerExtensions
{

	[Extension]
	public static void LogDebug(IDiagnosticLogger logger, string message, TArg arg) { }

	[Extension]
	internal static void LogDebug(SentryOptions options, string message, TArg arg) { }

	[Extension]
	public static void LogDebug(IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	internal static void LogDebug(SentryOptions options, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	internal static void LogDebug(SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) { }

	[Extension]
	public static void LogDebug(IDiagnosticLogger logger, string message) { }

	[Extension]
	internal static void LogDebug(SentryOptions options, string message) { }

	[Extension]
	public static void LogError(IDiagnosticLogger logger, Exception exception, string message) { }

	[Extension]
	public static void LogError(IDiagnosticLogger logger, string message) { }

	[Extension]
	public static void LogError(IDiagnosticLogger logger, Exception exception, string message, TArg arg) { }

	[Extension]
	internal static void LogError(SentryOptions options, Exception exception, string message, TArg arg) { }

	[Extension]
	public static void LogError(IDiagnosticLogger logger, Exception exception, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	internal static void LogError(SentryOptions options, Exception exception, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	public static void LogError(IDiagnosticLogger logger, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3) { }

	[Extension]
	internal static void LogError(SentryOptions options, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) { }

	[Extension]
	internal static void LogError(SentryOptions options, Exception exception, string message) { }

	[Extension]
	internal static void LogError(SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5) { }

	[Extension]
	internal static void LogError(SentryOptions options, string message) { }

	[Extension]
	internal static void LogError(SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) { }

	[Extension]
	internal static void LogFatal(SentryOptions options, Exception exception, string message) { }

	[Extension]
	internal static void LogFatal(SentryOptions options, string message) { }

	[Extension]
	internal static void LogIfEnabled(IDiagnosticLogger logger, SentryLevel level, Exception exception, string message) { }

	[Extension]
	internal static void LogIfEnabled(IDiagnosticLogger logger, SentryLevel level, Exception exception, string message, TArg arg) { }

	[Extension]
	internal static void LogIfEnabled(IDiagnosticLogger logger, SentryLevel level, Exception exception, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	internal static void LogIfEnabled(IDiagnosticLogger logger, SentryLevel level, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3) { }

	[Extension]
	internal static void LogIfEnabled(IDiagnosticLogger logger, SentryLevel level, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5) { }

	[Extension]
	internal static void LogIfEnabled(IDiagnosticLogger logger, SentryLevel level, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) { }

	[Extension]
	internal static void LogInfo(SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) { }

	[Extension]
	internal static void LogInfo(SentryOptions options, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	public static void LogInfo(IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	internal static void LogInfo(SentryOptions options, string message, TArg arg) { }

	[Extension]
	public static void LogInfo(IDiagnosticLogger logger, string message, TArg arg) { }

	[Extension]
	internal static void LogInfo(SentryOptions options, string message) { }

	[Extension]
	public static void LogInfo(IDiagnosticLogger logger, string message) { }

	[Extension]
	public static void LogWarning(IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2) { }

	[Extension]
	internal static void LogWarning(SentryOptions options, string message, TArg arg) { }

	[Extension]
	public static void LogWarning(IDiagnosticLogger logger, string message, TArg arg) { }

	[Extension]
	public static void LogWarning(IDiagnosticLogger logger, Exception exception, string message) { }

	[Extension]
	internal static void LogWarning(SentryOptions options, string message) { }

	[Extension]
	public static void LogWarning(IDiagnosticLogger logger, string message) { }

	[Extension]
	internal static void LogWarning(SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) { }

}

