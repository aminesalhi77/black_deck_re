namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class AppDomainAdapter : IAppDomain
{
	[CompilerGenerated]
	private static readonly AppDomainAdapter <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private UnhandledExceptionEventHandler UnhandledException; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private EventHandler ProcessExit; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException; //Field offset: 0x20

	[Nullable(2)]
	public override event EventHandler ProcessExit
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	[Nullable(2)]
	public override event UnhandledExceptionEventHandler UnhandledException
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public static AppDomainAdapter Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static AppDomainAdapter() { }

	private AppDomainAdapter() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_ProcessExit(EventHandler value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_UnhandledException(UnhandledExceptionEventHandler value) { }

	[CompilerGenerated]
	public override void add_UnobservedTaskException(EventHandler<UnobservedTaskExceptionEventArgs> value) { }

	[CompilerGenerated]
	public static AppDomainAdapter get_Instance() { }

	private void OnProcessExit(object sender, EventArgs e) { }

	[HandleProcessCorruptedStateExceptions]
	private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e) { }

	[HandleProcessCorruptedStateExceptions]
	private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_ProcessExit(EventHandler value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_UnhandledException(UnhandledExceptionEventHandler value) { }

	[CompilerGenerated]
	public override void remove_UnobservedTaskException(EventHandler<UnobservedTaskExceptionEventArgs> value) { }

}

