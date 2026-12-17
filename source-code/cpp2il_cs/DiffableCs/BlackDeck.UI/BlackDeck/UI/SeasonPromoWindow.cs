namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SeasonPromoWindow : BaseWindowWithData<SeasonWindowData>
{
	private const string DynamicSuffix = "{eventId}"; //Field offset: 0x0
	private static int MiddleCardAnimation; //Field offset: 0x0
	private const string Description2TextKey = "Windows.Season.Description2Text"; //Field offset: 0x0
	private const string CardNameColor = "FFD800"; //Field offset: 0x0
	private const string DynamicTitleTextKey = "Windows.Event.{eventId}.Title"; //Field offset: 0x0
	private const string DynamicOrderedTextKey = "Windows.Event.{eventId}.OrderedText"; //Field offset: 0x0
	private const string Description1TextKey = "Windows.Season.SeasonCardsLabel"; //Field offset: 0x0
	private static int AllCardsAnimation; //Field offset: 0x4
	[Header("Texts")]
	[SerializeField]
	private TMP_Text seasonOrderedText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text seasonTitleText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text seasonDescription1Text; //Field offset: 0x130
	[SerializeField]
	private TMP_Text seasonDescription2Text; //Field offset: 0x138
	[Header("Graphics")]
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x140
	[Header("Cards")]
	[SerializeField]
	private TMP_Text[] cardNameLabels; //Field offset: 0x148
	[SerializeField]
	private SeasonPromoCardUI[] newCards; //Field offset: 0x150
	[SerializeField]
	private SeasonSmallPromoCardItem[] promoCards; //Field offset: 0x158
	[SerializeField]
	private float cardSequentialAnimationDelay; //Field offset: 0x160
	[Header("CTA")]
	[SerializeField]
	private DefaultButton closeButton; //Field offset: 0x168
	[SerializeField]
	private DefaultButton seasonCtaButton; //Field offset: 0x170
	[Header("Other")]
	[SerializeField]
	private TimerBarUI seasonTimer; //Field offset: 0x178
	[SerializeField]
	private Animator cardsAnimator; //Field offset: 0x180
	private string _seasonId; //Field offset: 0x188
	private ILocalization _localization; //Field offset: 0x190
	private IModuleConfigCards _cardConfig; //Field offset: 0x198
	private IConfigMain _configMain; //Field offset: 0x1A0
	[Nullable(2)]
	private IFeatureSeason _featureSeason; //Field offset: 0x1A8
	[Nullable(2)]
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x1B0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	private static SeasonPromoWindow() { }

	public SeasonPromoWindow() { }

	public virtual WindowType get_WindowType() { }

	private String[] GetCardLocalizedNames(String[] cardIds) { }

	private void OnCloseButtonClicked() { }

	protected virtual void OnOpen() { }

	private void OnSeasonCtaButtonClicked() { }

	private void OnSmallCardClicked(IConfigCard cardConfig) { }

	private void OnTimerUpdated() { }

	private void OnValidate() { }

	public virtual void ResetElement() { }

	private void SetupCtaElements() { }

	private void UpdateGraphics(string spriteName) { }

	private void UpdateLocalization() { }

	private void UpdateNewCards(int currentWeek, ISeasonCardSchedule cardSchedule) { }

	private void UpdateOldPromoCards(String[] cardIds) { }

	private void UpdateUiElements() { }

}

