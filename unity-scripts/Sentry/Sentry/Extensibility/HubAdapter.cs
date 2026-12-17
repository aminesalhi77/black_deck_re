using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Sentry.Extensibility;

[DebuggerStepThrough]
public sealed class HubAdapter : IHub, ISentryClient, ISentryScopeManager
{
	public static readonly HubAdapter Instance;

	public bool IsEnabled
	{
		[DebuggerStepThrough]
		get
		{
			return false;
		}
	}

	private HubAdapter()
	{
	}

	[DebuggerStepThrough]
	public void ConfigureScope(Action<Scope> configureScope)
	{
	}

	[DebuggerStepThrough]
	public IDisposable PushScope()
	{
		return null;
	}

	[DebuggerStepThrough]
	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	[DebuggerStepThrough]
	public ISpan? GetSpan()
	{
		return null;
	}

	[DebuggerStepThrough]
	public void StartSession()
	{
	}

	[DebuggerStepThrough]
	public void PauseSession()
	{
	}

	[DebuggerStepThrough]
	public void ResumeSession()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerStepThrough]
	public SentryId CaptureEvent(SentryEvent evt, Scope? scope, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerStepThrough]
	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerStepThrough]
	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}
}
