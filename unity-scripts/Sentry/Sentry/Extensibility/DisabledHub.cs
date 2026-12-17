using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sentry.Extensibility;

public class DisabledHub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	public static readonly DisabledHub Instance;

	public bool IsEnabled => false;

	private DisabledHub()
	{
	}

	public void ConfigureScope(Action<Scope> configureScope)
	{
	}

	public IDisposable PushScope()
	{
		return null;
	}

	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	public ISpan? GetSpan()
	{
		return null;
	}

	public void StartSession()
	{
	}

	public void PauseSession()
	{
	}

	public void ResumeSession()
	{
	}

	public SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
