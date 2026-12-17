namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FeaturedBigCard : BaseElement
{
	[SerializeField]
	private GameObject cardImageState; //Field offset: 0x30
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x38
	[SerializeField]
	private Transform cardRoot; //Field offset: 0x40
	[SerializeField]
	private string cardWithEffectsPrefix; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
	private ValueTuple<CardWithEffects, CardWithEffectsCallback> _cardWithEffects; //Field offset: 0x50

	public FeaturedBigCard() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard configCard) { }

}

