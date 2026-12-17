namespace BlackDeck;

public class RepeatedTimerAction : ITimeModuleTask, ITimeModuleSubTask
{
	[Nullable(1)]
	private readonly Action _action; //Field offset: 0x10
	private readonly double _intervalSeconds; //Field offset: 0x18
	[CompilerGenerated]
	private DateTime <Time>k__BackingField; //Field offset: 0x20

	public private override DateTime Time
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[NullableContext(1)]
	public RepeatedTimerAction(Action action, double intervalSeconds) { }

	public override UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public override DateTime get_Time() { }

	[CompilerGenerated]
	private void set_Time(DateTime value) { }

}

