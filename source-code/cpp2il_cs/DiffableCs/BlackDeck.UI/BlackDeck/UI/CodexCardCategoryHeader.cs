namespace BlackDeck.UI;

public class CodexCardCategoryHeader : PoolElement
{
	[Nullable(1)]
	[SerializeField]
	private RarityLabelPanel rarityLabelPanel; //Field offset: 0x50

	public CodexCardCategoryHeader() { }

	public void Setup(RarityType rarity) { }

}

