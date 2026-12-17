namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactOfferCardUI : BaseElement
{
	[SerializeField]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x30
	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0x38
	[SerializeField]
	private UnitTypeIcon unitTypeIcon; //Field offset: 0x40
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x48
	[SerializeField]
	private CardHpBar cardHpBar; //Field offset: 0x50
	[SerializeField]
	[Space]
	private DefaultButton button; //Field offset: 0x58
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject cardState; //Field offset: 0x68
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x70
	private IDeckCard _deckCard; //Field offset: 0x78

	public ArtifactOfferCardUI() { }

	public void CardTap() { }

	public virtual void ResetElement() { }

	public void Setup(ICardBase cardBaseData = null) { }

	private void UpdateDataDeckCard() { }

}

