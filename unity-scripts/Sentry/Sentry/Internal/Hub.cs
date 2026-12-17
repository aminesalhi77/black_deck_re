using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Sentry.Infrastructure;

namespace Sentry.Internal;

internal class Hub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFlushAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Hub _003C_003E4__this;

		public TimeSpan timeout;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly object _sessionPauseLock;

	private readonly ISystemClock _clock;

	private readonly ISessionManager _sessionManager;

	private readonly SentryOptions _options;

	private readonly RandomValuesFactory _randomValuesFactory;

	private int _isPersistedSessionRecovered;

	private int _isEnabled;

	internal ConditionalWeakTable<Exception, ISpan> ExceptionToSpanMap { get; }

	internal IInternalScopeManager ScopeManager { get; }

	public bool IsEnabled => false;

	internal SentryOptions Options => null;

	private Scope CurrentScope => null;

	private ISentryClient CurrentClient => null;

	internal Hub(SentryOptions options, ISentryClient? client = null, ISessionManager? sessionManager = null, ISystemClock? clock = null, IInternalScopeManager? scopeManager = null, RandomValuesFactory? randomValuesFactory = null)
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

	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext, DynamicSamplingContext? dynamicSamplingContext)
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

	private ISpan GetLinkedSpan(SentryEvent evt)
	{
		return null;
	}

	private void ApplyTraceContextToEvent(SentryEvent evt, ISpan span)
	{
	}

	private void ApplyTraceContextToEvent(SentryEvent evt, SentryPropagationContext propagationContext)
	{
	}

	private void AddBreadcrumbForException(SentryEvent evt, Scope scope)
	{
	}

	public SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	private SentryId CaptureEvent(SentryEvent evt, SentryHint? hint, Scope scope)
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

	[AsyncStateMachine(typeof(_003CFlushAsync_003Ed__58))]
	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
