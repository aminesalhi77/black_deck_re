namespace SRDebugger.Services;

[Nullable(0)]
[NullableContext(1)]
public sealed class ConsoleFilterStateService
{
	[CompilerGenerated]
	private ConsoleStateChangedEventHandler FilterStateChange; //Field offset: 0x10
	private Boolean[] _states; //Field offset: 0x18

	public event ConsoleStateChangedEventHandler FilterStateChange
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public ConsoleFilterStateService() { }

	[CompilerGenerated]
	public void add_FilterStateChange(ConsoleStateChangedEventHandler value) { }

	public bool GetState(LogType type) { }

	private static LogType GetType(LogType type) { }

	[CompilerGenerated]
	public void remove_FilterStateChange(ConsoleStateChangedEventHandler value) { }

	public void SetState(LogType type, bool newState) { }

}

