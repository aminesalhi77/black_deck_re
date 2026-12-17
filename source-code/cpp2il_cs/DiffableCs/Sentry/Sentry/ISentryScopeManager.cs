namespace Sentry;

[NullableContext(1)]
public interface ISentryScopeManager
{

	public void ConfigureScope(Action<Scope> configureScope) { }

	public IDisposable PushScope() { }

}

