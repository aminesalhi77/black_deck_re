using System;

namespace Sentry;

public interface ISentryScopeManager
{
	void ConfigureScope(Action<Scope> configureScope);

	IDisposable PushScope();
}
