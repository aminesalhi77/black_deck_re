namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public class DisabledHub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	public static readonly DisabledHub Instance; //Field offset: 0x0

	public override bool IsEnabled
	{
		 get { } //Length: 8
	}

	private static DisabledHub() { }

	private DisabledHub() { }

	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	public override void CaptureTransaction(SentryTransaction transaction) { }

	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public override void ConfigureScope(Action<Scope> configureScope) { }

	public override void Dispose() { }

	public override Task FlushAsync(TimeSpan timeout) { }

	public override bool get_IsEnabled() { }

	[NullableContext(2)]
	public override ISpan GetSpan() { }

	public override void PauseSession() { }

	public override IDisposable PushScope() { }

	public override void ResumeSession() { }

	public override void StartSession() { }

	public override ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

}

