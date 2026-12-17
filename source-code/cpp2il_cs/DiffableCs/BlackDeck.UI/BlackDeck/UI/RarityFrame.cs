namespace BlackDeck.UI;

public class RarityFrame : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private Image rarityFrameImage; //Field offset: 0x30

	public RarityFrame() { }

	public Color GetColor(int rarityIndex) { }

	public void SetColor(Color color) { }

	public void Setup(int rarityIndex) { }

}

