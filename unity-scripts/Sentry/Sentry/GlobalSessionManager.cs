using System;
using System.Collections.Generic;
using Sentry.Infrastructure;

namespace Sentry;

internal class GlobalSessionManager : ISessionManager
{
	private readonly ISystemClock _clock;

	private readonly Func<string, PersistedSessionUpdate> _persistedSessionProvider;

	private readonly SentryOptions _options;

	private readonly string? _persistenceDirectoryPath;

	private SentrySession? _currentSession;

	private DateTimeOffset? _lastPauseTimestamp;

	public GlobalSessionManager(SentryOptions options, ISystemClock? clock = null, Func<string, PersistedSessionUpdate>? persistedSessionProvider = null)
	{
	}

	private void PersistSession(SessionUpdate update, DateTimeOffset? pauseTimestamp = null)
	{
	}

	private void DeletePersistedSession()
	{
	}

	public SessionUpdate? TryRecoverPersistedSession()
	{
		return null;
	}

	public SessionUpdate? StartSession()
	{
		return null;
	}

	private SessionUpdate EndSession(SentrySession session, DateTimeOffset timestamp, SessionEndStatus status)
	{
		return null;
	}

	public SessionUpdate? EndSession(DateTimeOffset timestamp, SessionEndStatus status)
	{
		return null;
	}

	public SessionUpdate? EndSession(SessionEndStatus status)
	{
		return null;
	}

	public void PauseSession()
	{
	}

	public IReadOnlyList<SessionUpdate> ResumeSession()
	{
		return null;
	}

	public SessionUpdate? ReportError()
	{
		return null;
	}
}
