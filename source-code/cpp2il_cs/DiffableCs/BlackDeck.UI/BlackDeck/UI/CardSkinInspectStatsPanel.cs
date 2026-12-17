namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinInspectStatsPanel : BaseElement
{
	[SerializeField]
	private GameObject defaultState; //Field offset: 0x30
	[SerializeField]
	private GameObject skinState; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TMP_Text skinNameText; //Field offset: 0x40
	[SerializeField]
	private Image skinBackImage; //Field offset: 0x48
	[SerializeField]
	[Space]
	private TMP_Text dedaultSkinDescriptionText; //Field offset: 0x50
	[SerializeField]
	[Space]
	private Image skinStateLineImage; //Field offset: 0x58
	[SerializeField]
	private Image skinStateLongLineImage; //Field offset: 0x60
	[SerializeField]
	[Space]
	private CardSkinItem cardSkinItem; //Field offset: 0x68
	[SerializeField]
	[Space]
	private CardSkinStaticParamPanel firstStatParamPanel; //Field offset: 0x70
	[SerializeField]
	private CardSkinStaticParamPanel secondStatParamPanel; //Field offset: 0x78
	[SerializeField]
	[Space]
	private CanvasGroup infoPanelCanvasGroup; //Field offset: 0x80
	[SerializeField]
	private CanvasGroup ownedPanelCanvasGroup; //Field offset: 0x88
	[SerializeField]
	private TMP_Text ownedSkinsText; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject maxState; //Field offset: 0x98
	[SerializeField]
	private GameObject unAssignState; //Field offset: 0xA0
	private IDeckCard _deckCard; //Field offset: 0xA8
	private IConfigCardSkin _cardSkin; //Field offset: 0xB0
	private CardSkinState _cardSkinState; //Field offset: 0xB8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0xC0
	private IFeatureCodex _featureCodex; //Field offset: 0xC8
	private ILocalization _localization; //Field offset: 0xD0
	private bool _isDefaultSkin; //Field offset: 0xD8

	public CardSkinInspectStatsPanel() { }

	private void CardSkinButtonAction() { }

	private void DisableButtonStates() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetupDefaultState(IDeckCard deckCard, CardSkinState cardSkinState) { }

	public void SetupSimpleSkinState(IDeckCard deckCard, int level, IConfigCardSkin cardSkin) { }

	private void SetupSkinName(IConfigCardSkin cardSkin) { }

	public void SetupSkinState(IDeckCard deckCard, IConfigCardSkin cardSkin, CardSkinState cardSkinState) { }

	private void SetupStatParamPanel(CardSkinStaticParamPanel paramPanel, AbilityStatsType statType, float value) { }

}

