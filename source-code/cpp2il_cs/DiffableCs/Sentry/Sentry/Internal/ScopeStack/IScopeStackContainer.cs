namespace Sentry.Internal.ScopeStack;

internal interface IScopeStackContainer
{

	[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 1, 1})]
	public KeyValuePair<Scope, ISentryClient>[] Stack
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public KeyValuePair<Scope, ISentryClient>[] get_Stack() { }

	public void set_Stack(KeyValuePair<Scope, ISentryClient>[] value) { }

}

