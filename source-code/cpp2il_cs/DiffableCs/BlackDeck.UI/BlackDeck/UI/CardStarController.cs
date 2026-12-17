namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardStarController : PoolElement
{
	[SerializeField]
	[Space]
	private CanvasGroup max; //Field offset: 0x50
	[SerializeField]
	[Space]
	private List<Image> starsImage; //Field offset: 0x58
	[SerializeField]
	private List<Sprite> starsSprite; //Field offset: 0x60

	public CardStarController() { }

	public virtual void ResetElement() { }

	public void Setup(int rarity, int maxRarity, bool isOffDisableStars = false) { }

	private void Validate(ref int value) { }

}

