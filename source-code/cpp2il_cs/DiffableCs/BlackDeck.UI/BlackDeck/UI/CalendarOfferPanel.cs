namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CalendarOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__13_0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private OfferPanel offerPanel; //Field offset: 0xC0
	[SerializeField]
	private GameObject disableState; //Field offset: 0xC8
	[SerializeField]
	private GameObject timerState; //Field offset: 0xD0
	[SerializeField]
	private GameObject alertState; //Field offset: 0xD8
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xE0
	[SerializeField]
	private RectTransform ribbonRect; //Field offset: 0xE8
	[SerializeField]
	private float ribbon1RewardPositionY; //Field offset: 0xF0
	[SerializeField]
	private float ribbonOtherRewardPositionY; //Field offset: 0xF4
	private bool _isTimerState; //Field offset: 0xF8
	private IFeatureTimer _featureTimer; //Field offset: 0x100

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public CalendarOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	public virtual float GetHeight() { }

	public void OnCalendarTap() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void TimerUpdated() { }

}

