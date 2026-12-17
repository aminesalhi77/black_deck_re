namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class TimerElement
{
	[CompilerGenerated]
	private Action<TimeSpan> OnTick; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnComplete; //Field offset: 0x18
	[CompilerGenerated]
	private Action<TimeSpan> OnStart; //Field offset: 0x20
	private TimeSpan _duration; //Field offset: 0x28
	private readonly Nullable<ResourceType> _resourceType; //Field offset: 0x30
	private readonly Nullable<TimersType> _timerType; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsTimerStarted>k__BackingField; //Field offset: 0x40
	private IFeatureTimer _featureTimer; //Field offset: 0x48

	public event Action OnComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action<TimeSpan> OnStart
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<TimeSpan> OnTick
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public TimeSpan GetDuration
	{
		 get { } //Length: 8
	}

	public private bool IsTimerStarted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public TimerElement(ResourceType resourceType, bool autoStart, Action<TimeSpan> start = null, Action<TimeSpan> tick = null, Action complete = null) { }

	public TimerElement(TimersType timerType, bool autoStart, Action<TimeSpan> start = null, Action<TimeSpan> tick = null, Action complete = null) { }

	[CompilerGenerated]
	public void add_OnComplete(Action value) { }

	[CompilerGenerated]
	public void add_OnStart(Action<TimeSpan> value) { }

	[CompilerGenerated]
	public void add_OnTick(Action<TimeSpan> value) { }

	public TimeSpan get_GetDuration() { }

	[CompilerGenerated]
	public bool get_IsTimerStarted() { }

	[CompilerGenerated]
	public void remove_OnComplete(Action value) { }

	[CompilerGenerated]
	public void remove_OnStart(Action<TimeSpan> value) { }

	[CompilerGenerated]
	public void remove_OnTick(Action<TimeSpan> value) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_IsTimerStarted(bool value) { }

	public void StartTimer() { }

	private void TimerComplete() { }

	private void TimerUpdatedHandler() { }

}

