using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Sentry;

public interface ISentryClient
{
	bool IsEnabled { get; }

	SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null);

	[EditorBrowsable(EditorBrowsableState.Never)]
	void CaptureTransaction(SentryTransaction transaction);

	[EditorBrowsable(EditorBrowsableState.Never)]
	void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint);

	void CaptureSession(SessionUpdate sessionUpdate);

	Task FlushAsync(TimeSpan timeout);
}
