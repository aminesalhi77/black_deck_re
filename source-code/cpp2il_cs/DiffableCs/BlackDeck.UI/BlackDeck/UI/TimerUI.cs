namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TimerUI : MonoBehaviour
{
	[SerializeField]
	private GameObject root; //Field offset: 0x20
	[SerializeField]
	[Space]
	protected ClockAnimation clockAnimation; //Field offset: 0x28
	[SerializeField]
	protected TextMeshProUGUI timerText; //Field offset: 0x30
	[CompilerGenerated]
	private Action<TimeSpan> OnRefreshTimer; //Field offset: 0x38
	protected TimerElement TimerElement; //Field offset: 0x40

	public event Action<TimeSpan> OnRefreshTimer
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public TimeSpan Duration
	{
		 get { } //Length: 108
	}

	public TimerUI() { }

	[CompilerGenerated]
	public void add_OnRefreshTimer(Action<TimeSpan> value) { }

	public TimeSpan get_Duration() { }

	public override void Hide() { }

	protected override void OnComplete() { }

	protected override void OnTick(TimeSpan value) { }

	protected override void OnTimerStart(TimeSpan value) { }

	protected override void RefreshTimerText(TimeSpan value) { }

	[CompilerGenerated]
	public void remove_OnRefreshTimer(Action<TimeSpan> value) { }

	public override void Show() { }

	public override void StartTimer(ResourceType resourceType) { }

	public override void StartTimer(TimersType timerType) { }

	public override void StopTimer() { }

}

