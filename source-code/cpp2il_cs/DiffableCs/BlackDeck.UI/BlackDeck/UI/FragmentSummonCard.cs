namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonCard : CardBaseUI
{
	[Header("Fragment Summon Card Components")]
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x90
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x98
	[SerializeField]
	private CanvasGroup lockPanelCanvasGroup; //Field offset: 0xA0
	[SerializeField]
	private Image priceHideImage; //Field offset: 0xA8
	[SerializeField]
	private Image completedImage; //Field offset: 0xB0
	private IConfigCard _cardConfig; //Field offset: 0xB8
	private IDeckCard _deckCard; //Field offset: 0xC0
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0xC8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xD0
	private readonly string _fragmentShardFormat; //Field offset: 0xD8

	public string CardId
	{
		 get { } //Length: 164
	}

	public FragmentSummonCard() { }

	public string get_CardId() { }

	public void OnCardTap() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard configCard, bool isLocked) { }

	private void UpdatePrice() { }

}

