namespace SRDebugger.Services;

[NullableContext(1)]
public interface IConsoleService
{

	public event ConsoleUpdatedEventHandler Error
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event ConsoleUpdatedEventHandler Updated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyList<ConsoleEntry> AllEntries
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ConsoleEntry> Entries
	{
		 get { } //Length: 0
	}

	public int ErrorCount
	{
		 get { } //Length: 0
	}

	public int InfoCount
	{
		 get { } //Length: 0
	}

	public bool LoggingEnabled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool LogHandlerIsOverriden
	{
		 get { } //Length: 0
	}

	public int WarningCount
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Error(ConsoleUpdatedEventHandler value) { }

	[CompilerGenerated]
	public void add_Updated(ConsoleUpdatedEventHandler value) { }

	public void Clear() { }

	public IReadOnlyList<ConsoleEntry> get_AllEntries() { }

	public IReadOnlyList<ConsoleEntry> get_Entries() { }

	public int get_ErrorCount() { }

	public int get_InfoCount() { }

	public bool get_LoggingEnabled() { }

	public bool get_LogHandlerIsOverriden() { }

	public int get_WarningCount() { }

	[CompilerGenerated]
	public void remove_Error(ConsoleUpdatedEventHandler value) { }

	[CompilerGenerated]
	public void remove_Updated(ConsoleUpdatedEventHandler value) { }

	public void set_LoggingEnabled(bool value) { }

}

