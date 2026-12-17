namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardStatsPanel : BaseElement
{
	[SerializeField]
	private StatPanel strengthStatPanel; //Field offset: 0x30
	[SerializeField]
	private StatPanel criticalDamageStatPanel; //Field offset: 0x38
	[SerializeField]
	private StatPanel criticalChanceStatPanel; //Field offset: 0x40
	[SerializeField]
	private string goodFormatString; //Field offset: 0x48
	[SerializeField]
	private string badFormatString; //Field offset: 0x50
	private IDeckCard _deckCard; //Field offset: 0x58

	public CardStatsPanel() { }

	private string AddArtifactsStat(BigNumber totalValue, BigNumber artifactsValue, bool isPercent) { }

	private string AddArtifactsStat(float totalValue, float artifactsValue, bool isPercent) { }

	public void Setup(IDeckCard cardData) { }

	public void UpdateStats() { }

}

