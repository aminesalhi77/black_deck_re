namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SeasonRulesPopUp : BaseWindowWithData<SeasonRulesPopUpData>
{
	private const string scoreTextKey = "PopUps.Season.RulesPopUp.ScoreText"; //Field offset: 0x0
	private const string trophyTextKey = "PopUps.Season.RulesPopUp.TrohyText"; //Field offset: 0x0
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x120
	[Header("Cards")]
	[SerializeField]
	private SeasonSmallPromoCardItem[] promoCards; //Field offset: 0x128
	[SerializeField]
	private SummonCardBaseUI[] newCards; //Field offset: 0x130
	[Header("Resources")]
	[SerializeField]
	private DownloadImage[] scoreImages; //Field offset: 0x138
	[SerializeField]
	private DownloadImage[] chipImages; //Field offset: 0x140
	[Header("ColorElements")]
	[SerializeField]
	private TrophyRoadLevelItem levelItem; //Field offset: 0x148
	[SerializeField]
	private TrophyRoadColorElement[] colorElements; //Field offset: 0x150
	[Header("Texts")]
	[SerializeField]
	private TMP_Text scoreText; //Field offset: 0x158
	[SerializeField]
	private TMP_Text trophyText; //Field offset: 0x160
	private IConfig _config; //Field offset: 0x168
	private ILocalization _localization; //Field offset: 0x170
	private IFeatureSeason _featureSeason; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SeasonRulesPopUp() { }

	public virtual WindowType get_WindowType() { }

	private void LocalizeTexts() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnSmallCardClicked(IConfigCard cardConfig) { }

	protected virtual void ResetWindow() { }

	private void SetupGraphics() { }

	private void UpdateNewCards(IReadOnlyList<IConfigCard> cards) { }

	private void UpdateOldPromoCards(IReadOnlyList<IConfigCard> cards) { }

}

