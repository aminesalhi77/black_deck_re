namespace Sentry;

[NullableContext(1)]
public interface ISentryClient
{

	public bool IsEnabled
	{
		 get { } //Length: 0
	}

	[NullableContext(2)]
	public SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	public void CaptureSession(SessionUpdate sessionUpdate) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public void CaptureTransaction(SentryTransaction transaction) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public Task FlushAsync(TimeSpan timeout) { }

	public bool get_IsEnabled() { }

}

