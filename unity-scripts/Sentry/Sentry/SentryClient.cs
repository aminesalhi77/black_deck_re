using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Internal;
using Sentry.Protocol.Envelopes;

namespace Sentry;

public class SentryClient : ISentryClient, IDisposable
{
	private readonly SentryOptions _options;

	private readonly ISessionManager _sessionManager;

	private readonly RandomValuesFactory _randomValuesFactory;

	private readonly Enricher _enricher;

	internal IBackgroundWorker Worker { get; }

	internal SentryOptions Options => null;

	public bool IsEnabled => false;

	internal SentryClient(SentryOptions options, IBackgroundWorker? worker = null, RandomValuesFactory? randomValuesFactory = null, ISessionManager? sessionManager = null)
	{
	}

	public SentryId CaptureEvent(SentryEvent? @event, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	private SentryTransaction BeforeSendTransaction(SentryTransaction transaction, SentryHint hint)
	{
		return null;
	}

	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	private SentryId DoSendEvent(SentryEvent @event, SentryHint? hint, Scope? scope)
	{
		return default;
	}

	private IReadOnlyCollection<Exception?>? ApplyExceptionFilters(Exception? exception)
	{
		return null;
	}

	public bool CaptureEnvelope(Envelope envelope)
	{
		return false;
	}

	private SentryEvent? BeforeSend(SentryEvent? @event, SentryHint hint)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
