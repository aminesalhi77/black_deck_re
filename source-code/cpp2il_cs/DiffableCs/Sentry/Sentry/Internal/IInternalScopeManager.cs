namespace Sentry.Internal;

[NullableContext(1)]
internal interface IInternalScopeManager : ISentryScopeManager, IDisposable
{

	public KeyValuePair<Scope, ISentryClient> GetCurrent() { }

}

