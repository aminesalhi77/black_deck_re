namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardLootPanel : PoolElement
{
	[SerializeField]
	private TMP_Text cardName; //Field offset: 0x50
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x58
	[SerializeField]
	private PanelCardRarity cardRarity; //Field offset: 0x60
	[SerializeField]
	private RectTransform starsRect; //Field offset: 0x68
	[SerializeField]
	private ParticleSystem particleSystem; //Field offset: 0x70
	private ILocalization _localization; //Field offset: 0x78
	private IAssets _assets; //Field offset: 0x80
	private IUI _ui; //Field offset: 0x88
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x90
	[Nullable(2)]
	private CardStarController _cardStarController; //Field offset: 0x98
	private IConfigCard _card; //Field offset: 0xA0

	public CardLootPanel() { }

	public void OnClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void ResetParticleSystem() { }

	public void Setup(IConfigCard card, MinMaxGradient color) { }

	private void SetupStars(int rarity) { }

}

