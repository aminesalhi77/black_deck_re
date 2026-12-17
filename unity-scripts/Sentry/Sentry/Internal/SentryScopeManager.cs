using System;
using System.Collections.Generic;
using Sentry.Internal.ScopeStack;

namespace Sentry.Internal;

internal sealed class SentryScopeManager : IInternalScopeManager, ISentryScopeManager, IDisposable
{
	private sealed class ScopeSnapshot : IDisposable
	{
		private readonly SentryOptions _options;

		private readonly KeyValuePair<Scope, ISentryClient>[] _snapshot;

		private readonly SentryScopeManager _scopeManager;

		public ScopeSnapshot(SentryOptions options, KeyValuePair<Scope, ISentryClient>[] snapshot, SentryScopeManager scopeManager)
		{
		}

		public void Dispose()
		{
		}
	}

	private readonly SentryOptions _options;

	public IScopeStackContainer ScopeStackContainer { get; }

	private KeyValuePair<Scope, ISentryClient>[] ScopeAndClientStack
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private Func<KeyValuePair<Scope, ISentryClient>[]> NewStack { get; }

	private bool IsGlobalMode => false;

	public SentryScopeManager(SentryOptions options, ISentryClient rootClient)
	{
	}

	public KeyValuePair<Scope, ISentryClient> GetCurrent()
	{
		return default;
	}

	public void ConfigureScope(Action<Scope>? configureScope)
	{
	}

	public IDisposable PushScope()
	{
		return null;
	}

	public IDisposable? PushScope<TState>(TState? state)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
