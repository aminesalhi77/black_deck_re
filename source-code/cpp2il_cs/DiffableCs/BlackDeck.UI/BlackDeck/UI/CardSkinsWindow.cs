namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class CardSkinsWindow : BaseWindowWithData<CardSkinsWindowData>, ITopPanelWindow
{
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x130
	[SerializeField]
	private VerticalLayoutGroup scrollContentLayoutGroup; //Field offset: 0x138
	[SerializeField]
	[Space]
	private GameObject emptySkinPanel; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TMP_Text strenghtTotalStatsText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text critDamageTotalStatsText; //Field offset: 0x150
	[SerializeField]
	private TMP_Text critRateTotalStatsText; //Field offset: 0x158
	[SerializeField]
	private TMP_Text antiCritDamageTotalStatsText; //Field offset: 0x160
	[SerializeField]
	private TMP_Text antiCritRateTotalStatsText; //Field offset: 0x168
	private IAssets _assets; //Field offset: 0x170
	private ILocalization _localization; //Field offset: 0x178
	private IFeatureDungeons _featureDungeons; //Field offset: 0x180
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x188
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x190
	private CardSkinPanel _defaultSkinPanel; //Field offset: 0x198
	private readonly List<CardSkinPanel> _cardSkinPanels; //Field offset: 0x1A0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinsWindow() { }

	private void CheckScroll() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck) { }

	private void OnCardSkinChanged() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupDefaultSkinPanel() { }

	private void SetupSkinsPanels() { }

	public void ShowInfoOnClick() { }

	private void UpdateStatText(TMP_Text text, float fullValue, float skinsValue, AbilityStatsType statType) { }

	private void UpdateStatText(TMP_Text text, BigNumber fullValue, BigNumber skinsValue, AbilityStatsType statType) { }

	private void UpdateTotalStatTexts() { }

}

