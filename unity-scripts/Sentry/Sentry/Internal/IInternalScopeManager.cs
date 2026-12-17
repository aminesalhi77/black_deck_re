using System;
using System.Collections.Generic;

namespace Sentry.Internal;

internal interface IInternalScopeManager : ISentryScopeManager, IDisposable
{
	KeyValuePair<Scope, ISentryClient> GetCurrent();
}
