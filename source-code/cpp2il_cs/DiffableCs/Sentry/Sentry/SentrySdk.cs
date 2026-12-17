namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public static class SentrySdk
{
	[NullableContext(0)]
	private class DisposeHandle : IDisposable
	{
		[Nullable(1)]
		private IHub _localHub; //Field offset: 0x10

		[NullableContext(1)]
		public DisposeHandle(IHub hub) { }

		public override void Dispose() { }

	}

	internal static IHub CurrentHub; //Field offset: 0x0

	[Nullable(2)]
	internal static SentryOptions CurrentOptions
	{
		[NullableContext(2)]
		internal get { } //Length: 88
	}

	public static bool IsEnabled
	{
		[DebuggerStepThrough]
		 get { } //Length: 200
	}

	private static SentrySdk() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static void AddBreadcrumb(string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public static SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	public static SentryId CaptureException(Exception exception) { }

	[DebuggerStepThrough]
	public static void CaptureSession(SessionUpdate sessionUpdate) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public static void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static void CaptureTransaction(SentryTransaction transaction) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static void Close() { }

	[DebuggerStepThrough]
	public static void ConfigureScope(Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public static Task FlushAsync(TimeSpan timeout) { }

	[NullableContext(2)]
	internal static SentryOptions get_CurrentOptions() { }

	[DebuggerStepThrough]
	public static bool get_IsEnabled() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static ISpan GetSpan() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static IDisposable Init(SentryOptions options) { }

	public static IDisposable Init(Action<SentryOptions> configureOptions) { }

	internal static IHub InitHub(SentryOptions options) { }

	private static void LogWarningIfProfilingMisconfigured(SentryOptions options, string info) { }

	[DebuggerStepThrough]
	public static void PauseSession() { }

	[DebuggerStepThrough]
	public static IDisposable PushScope() { }

	[DebuggerStepThrough]
	public static void ResumeSession() { }

	[DebuggerStepThrough]
	public static void StartSession() { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation) { }

	internal static IDisposable UseHub(IHub hub) { }

}

