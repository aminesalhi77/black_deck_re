namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UITimerAction
{
	[CompilerGenerated]
	private readonly Action <Action>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Delay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <RealTime>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <StartTime>k__BackingField; //Field offset: 0x20

	public Action Action
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float Delay
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool RealTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float StartTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UITimerAction(Action action, float delay, bool realTime = false) { }

	[CompilerGenerated]
	public Action get_Action() { }

	[CompilerGenerated]
	public float get_Delay() { }

	[CompilerGenerated]
	public bool get_RealTime() { }

	[CompilerGenerated]
	public float get_StartTime() { }

}

