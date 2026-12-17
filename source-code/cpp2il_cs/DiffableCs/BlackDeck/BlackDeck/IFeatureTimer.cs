namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTimer : IFeature
{

	public event Action OnDayCircleChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnTimerUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsAvailable
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnDayCircleChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnTimerUpdated(Action value) { }

	public bool get_IsAvailable() { }

	public TimeSpan GetLeftTime(TimersType timerType) { }

	public TimeSpan GetLeftTime(DateTime dataTime) { }

	public TimeSpan GetPassedTime(IDataPlayer player, TimersType timerType) { }

	public TimeSpan GetPassedTime(DateTime dataTime) { }

	public TimeSpan GetResourceLeftTime(ResourceType resource) { }

	public DateTime GetServerTime() { }

	public TimeSpan GetTemporaryResourceLeftTime(ResourceType resource) { }

	public DateTime GetTime() { }

	public DateTime GetTime(TimeSpan shift) { }

	public DateTime GetTimer(TimersType timerType) { }

	public DateTime GetUtcTime() { }

	[CompilerGenerated]
	public void remove_OnDayCircleChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnTimerUpdated(Action value) { }

}

