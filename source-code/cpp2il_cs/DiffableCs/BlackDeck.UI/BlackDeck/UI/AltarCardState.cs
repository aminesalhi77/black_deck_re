namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AltarCardState : BaseElement
{
	[SerializeField]
	private RectTransform animationCardRoot; //Field offset: 0x30
	[SerializeField]
	private TMP_Text healthText; //Field offset: 0x38
	private IDeckCard _deckCard; //Field offset: 0x40
	private string _image; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"target", "fallback"})]
	private ValueTuple<IPoolElement, IPoolElement> _altarAnimationCard; //Field offset: 0x50

	public AltarCardState() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

	public void Setup(string image) { }

	public void UpdateHp(IDeckCard deckCard) { }

}

