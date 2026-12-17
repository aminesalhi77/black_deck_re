using System.Collections.Generic;

namespace Sentry;

internal interface ISessionManager
{
	SessionUpdate? TryRecoverPersistedSession();

	SessionUpdate? StartSession();

	SessionUpdate? EndSession(SessionEndStatus status);

	void PauseSession();

	IReadOnlyList<SessionUpdate> ResumeSession();

	SessionUpdate? ReportError();
}
