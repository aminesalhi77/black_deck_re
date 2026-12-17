namespace SRDebugger.Services;

[NullableContext(1)]
public interface IConsoleFilterState
{

	public event ConsoleStateChangedEventHandler FilterStateChange
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_FilterStateChange(ConsoleStateChangedEventHandler value) { }

	public bool GetConsoleFilterState(LogType logType) { }

	[CompilerGenerated]
	public void remove_FilterStateChange(ConsoleStateChangedEventHandler value) { }

	public void SetConsoleFilterState(LogType logType, bool enabled) { }

}

