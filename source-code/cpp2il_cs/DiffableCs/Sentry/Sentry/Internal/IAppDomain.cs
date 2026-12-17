namespace Sentry.Internal;

[NullableContext(1)]
internal interface IAppDomain
{

	public event EventHandler ProcessExit
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event UnhandledExceptionEventHandler UnhandledException
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_ProcessExit(EventHandler value) { }

	[CompilerGenerated]
	public void add_UnhandledException(UnhandledExceptionEventHandler value) { }

	[CompilerGenerated]
	public void add_UnobservedTaskException(EventHandler<UnobservedTaskExceptionEventArgs> value) { }

	[CompilerGenerated]
	public void remove_ProcessExit(EventHandler value) { }

	[CompilerGenerated]
	public void remove_UnhandledException(UnhandledExceptionEventHandler value) { }

	[CompilerGenerated]
	public void remove_UnobservedTaskException(EventHandler<UnobservedTaskExceptionEventArgs> value) { }

}

