namespace Assets.StompyRobot.SRDebugger.Scripts.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IConsoleFilterState))]
public sealed class ConsoleFilterStateService : IConsoleFilterState
{
	[CompilerGenerated]
	private ConsoleStateChangedEventHandler FilterStateChange; //Field offset: 0x10
	private readonly Boolean[] _states; //Field offset: 0x18

	public override event ConsoleStateChangedEventHandler FilterStateChange
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public ConsoleFilterStateService() { }

	[CompilerGenerated]
	public override void add_FilterStateChange(ConsoleStateChangedEventHandler value) { }

	public override bool GetConsoleFilterState(LogType type) { }

	private static LogType GetType(LogType type) { }

	[CompilerGenerated]
	public override void remove_FilterStateChange(ConsoleStateChangedEventHandler value) { }

	public override void SetConsoleFilterState(LogType type, bool newState) { }

}

