namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinPanel : PoolElement
{
	[SerializeField]
	private GameObject openState; //Field offset: 0x50
	[SerializeField]
	private GameObject closeState; //Field offset: 0x58
	[SerializeField]
	[Space]
	private GameObject unSelectSkinButton; //Field offset: 0x60
	[SerializeField]
	private GameObject selectSkinButton; //Field offset: 0x68
	[SerializeField]
	[Space]
	private RectTransform lockButtonRect; //Field offset: 0x70
	[SerializeField]
	[Space]
	private CardSkinStatsPanel statsPanel; //Field offset: 0x78
	[SerializeField]
	[Space]
	private GameObject highlightState; //Field offset: 0x80
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x88
	private IDeckCard _deckCard; //Field offset: 0x90
	private IConfigCardSkin _cardSkin; //Field offset: 0x98
	private bool _isDefaultSkin; //Field offset: 0xA0

	public CardSkinPanel() { }

	public virtual void OnCreate() { }

	public void RefreshPanel(bool isDefault) { }

	public virtual void ResetElement() { }

	public void SelectCardSkinTap() { }

	public void SetupDefaultSkinPanel(IDeckCard deckCard) { }

	public void SetupSkinPanel(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	public void UnlockCardSkinTap() { }

}

