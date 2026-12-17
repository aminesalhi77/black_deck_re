namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WelcomeOfferPopUp : BaseWindowWithData<OfferPopUpWindowData>, IAnalyticsWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<WelcomeOfferItem, Boolean> <>9__28_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataSegment, Boolean> <>9__36_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataSegment, String> <>9__36_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics>b__36_0(IDataSegment s) { }

		[NullableContext(0)]
		internal string <BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics>b__36_1(IDataSegment s) { }

		[NullableContext(0)]
		internal bool <OnCloseTap>b__28_0(WelcomeOfferItem d) { }

	}

	[SerializeField]
	private DownloadImage backImage; //Field offset: 0x120
	[SerializeField]
	private TimerBarUI nextRewardTimerBar; //Field offset: 0x128
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x130
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x138
	[SerializeField]
	private RectTransform line1; //Field offset: 0x140
	[SerializeField]
	private RectTransform line2; //Field offset: 0x148
	[SerializeField]
	private GameObject nextRewardTimerState; //Field offset: 0x150
	[SerializeField]
	private GameObject timerState; //Field offset: 0x158
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x160
	private IFeatureOffers _featureOffers; //Field offset: 0x168
	private IFeatureTimer _featureTimer; //Field offset: 0x170
	private IDataOfferActive _progress; //Field offset: 0x178
	private SourceType _source; //Field offset: 0x180
	private IOfferConfig _config; //Field offset: 0x188
	private IOfferConfig _buyOfferConfig; //Field offset: 0x190
	private IReadOnlyList<IDataOfferActive> _progressOtherOffers; //Field offset: 0x198
	private readonly List<WelcomeOfferItem> _items; //Field offset: 0x1A0
	private IEventTime _eventTime; //Field offset: 0x1A8
	private bool _isTimerState; //Field offset: 0x1B0
	private int _activeIndex; //Field offset: 0x1B4
	private IDataOfferActive _activeOffer; //Field offset: 0x1B8
	private UniTask _buyOffer; //Field offset: 0x1C0

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.ScreenShowAnalytics
	{
		private get { } //Length: 2500
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WelcomeOfferPopUp() { }

	private void AddItems(int startIndex, int endIndex, RectTransform root) { }

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	private void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	public void OnCloseTap() { }

	public virtual void OnCreate() { }

	private void OnOfferClaim(WelcomeOfferItem item) { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupConfig() { }

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	private void UpdateTimer() { }

}

