namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinStatsPanel : BaseElement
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
	private CardSkinItem cardSkinItem; //Field offset: 0x50
	[SerializeField]
	[Space]
	private CardSkinStaticParamPanel firstStatParamPanel; //Field offset: 0x58
	[SerializeField]
	private CardSkinStaticParamPanel secondStatParamPanel; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TMP_Text ownedSkinsText; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject maxState; //Field offset: 0x70
	[SerializeField]
	private GameObject unlockButtonState; //Field offset: 0x78
	[SerializeField]
	private GameObject upgradeButtonState; //Field offset: 0x80
	[SerializeField]
	private GameObject assignButtonState; //Field offset: 0x88
	private IDeckCard _deckCard; //Field offset: 0x90
	private IConfigCardSkin _cardSkin; //Field offset: 0x98
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0xA0
	private IFeatureCodex _featureCodex; //Field offset: 0xA8
	private ILocalization _localization; //Field offset: 0xB0
	private bool _isDefaultSkin; //Field offset: 0xB8
	private Action _buttonAction; //Field offset: 0xC0

	public CardSkinStatsPanel() { }

	public void AssignCardSkinTap() { }

	private void CardSkinButtonAction() { }

	private void DisableButtonStates() { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetupDefaultState(IDeckCard deckCard) { }

	public void SetupSkinState(IDeckCard deckCard, IConfigCardSkin cardSkin, CardSkinState cardSkinState) { }

	private void SetupStatParamPanel(CardSkinStaticParamPanel paramPanel, AbilityStatsType statType, float value) { }

	private void SetupStats(int level) { }

	public void UnlockCardSkinTap() { }

	public void UpgradeCardSkinTap() { }

}

