namespace BlackDeck.UI;

public class StarsPanel : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private List<Image> stars; //Field offset: 0x30
	[SerializeField]
	private Color normalColor; //Field offset: 0x38
	[SerializeField]
	private Color ascensionColor; //Field offset: 0x48

	public StarsPanel() { }

	public void Setup(int rarity, int ascension = 0) { }

}

