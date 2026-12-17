namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SeasonNewWeekWindow : BaseWindowWithData<SeasonNewWeekWindowData>, ILocalizable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, Boolean> <>9__38_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, String> <>9__38_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ValidateLocalizations>b__38_0(IConfigLiveOpsEvent liveOps) { }

		[NullableContext(0)]
		internal string <ValidateLocalizations>b__38_1(IConfigLiveOpsEvent liveOps) { }

	}

	private const string CardNameColor = "FFD800"; //Field offset: 0x0
	private const string SeasonWeekLabelKey = "Windows.Season.NewWeek.WeekLabel"; //Field offset: 0x0
	private const string DontMissOutLabelKey = "Windows.Season.NewWeek.DontMissOutLabel"; //Field offset: 0x0
	private const string DynamicTitleTextKey = "Windows.Event.{eventId}.Title"; //Field offset: 0x0
	private const string DynamicOrderedTextKey = "Windows.Event.{eventId}.OrderedText"; //Field offset: 0x0
	private const string DynamicSuffix = "{eventId}"; //Field offset: 0x0
	private const string SeasonWeekCardsLabelKey = "Windows.Season.NewWeek.WeekCardsLabel"; //Field offset: 0x0
	[Header("Texts")]
	[SerializeField]
	private TMP_Text seasonOrderedText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text seasonTitle; //Field offset: 0x128
	[SerializeField]
	private TMP_Text weekLabel; //Field offset: 0x130
	[SerializeField]
	private TMP_Text weeklyCardsLabel; //Field offset: 0x138
	[SerializeField]
	private TMP_Text dontMissOutLabel; //Field offset: 0x140
	[SerializeField]
	private TMP_Text[] cardNameLabels; //Field offset: 0x148
	[Header("Cards")]
	[SerializeField]
	private SeasonPromoCardUI[] newCards; //Field offset: 0x150
	[Header("Graphics")]
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x158
	[Header("CTA")]
	[SerializeField]
	private DefaultButton closeButton; //Field offset: 0x160
	[SerializeField]
	private DefaultButton seasonCtaButton; //Field offset: 0x168
	[Header("Other")]
	[SerializeField]
	private TimerBarUI seasonTimer; //Field offset: 0x170
	private ILocalization _localization; //Field offset: 0x178
	private IAssets _assets; //Field offset: 0x180
	private IUI _ui; //Field offset: 0x188
	private IFeatureSeason _featureSeason; //Field offset: 0x190
	private IFeatureSummon _featureSummon; //Field offset: 0x198
	private string _seasonId; //Field offset: 0x1A0
	private string _summonType; //Field offset: 0x1A8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SeasonNewWeekWindow() { }

	public virtual WindowType get_WindowType() { }

	private void OnCloseButtonClicked() { }

	protected virtual void OnOpen() { }

	private void OnSeasonCtaButtonClicked() { }

	private void OnTimerUpdated() { }

	private void OnValidate() { }

	public virtual void ResetElement() { }

	private void SetupCtaElements() { }

	private void UpdateGraphics(string spriteName) { }

	private void UpdateLocalization() { }

	private void UpdateNewCards(int currentWeek, ISeasonCardSchedule cardSchedule) { }

	private void UpdateUiElements() { }

	public override LocalizationValidationResult ValidateLocalizations(ILocalization localization) { }

}

