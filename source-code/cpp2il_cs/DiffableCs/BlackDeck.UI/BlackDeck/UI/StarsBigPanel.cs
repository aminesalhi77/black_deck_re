namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StarsBigPanel : BaseElement
{
	[SerializeField]
	private List<Image> stars; //Field offset: 0x30
	[SerializeField]
	private List<Image> ascensionStars; //Field offset: 0x38

	public StarsBigPanel() { }

	public void Setup(int rarity, int ascension) { }

}

