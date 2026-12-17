namespace Sentry.Extensibility;

[DebuggerStepThrough]
[Nullable(0)]
[NullableContext(1)]
public sealed class HubAdapter : IHub, ISentryClient, ISentryScopeManager
{
	public static readonly HubAdapter Instance; //Field offset: 0x0

	public override bool IsEnabled
	{
		[DebuggerStepThrough]
		 get { } //Length: 80
	}

	private static HubAdapter() { }

	private HubAdapter() { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent evt, Scope scope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void CaptureTransaction(SentryTransaction transaction) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	[DebuggerStepThrough]
	public override void ConfigureScope(Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override Task FlushAsync(TimeSpan timeout) { }

	[DebuggerStepThrough]
	public override bool get_IsEnabled() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override ISpan GetSpan() { }

	[DebuggerStepThrough]
	public override void PauseSession() { }

	[DebuggerStepThrough]
	public override IDisposable PushScope() { }

	[DebuggerStepThrough]
	public override void ResumeSession() { }

	[DebuggerStepThrough]
	public override void StartSession() { }

	[DebuggerStepThrough]
	public override ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

}

