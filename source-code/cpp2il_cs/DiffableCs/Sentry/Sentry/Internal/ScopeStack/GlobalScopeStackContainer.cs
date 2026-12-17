namespace Sentry.Internal.ScopeStack;

internal class GlobalScopeStackContainer : IScopeStackContainer
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 1, 1})]
	private KeyValuePair<Scope, ISentryClient>[] <Stack>k__BackingField; //Field offset: 0x10

	[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 1, 1})]
	public override KeyValuePair<Scope, ISentryClient>[] Stack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public GlobalScopeStackContainer() { }

	[CompilerGenerated]
	public override KeyValuePair<Scope, ISentryClient>[] get_Stack() { }

	[CompilerGenerated]
	public override void set_Stack(KeyValuePair<Scope, ISentryClient>[] value) { }

}

