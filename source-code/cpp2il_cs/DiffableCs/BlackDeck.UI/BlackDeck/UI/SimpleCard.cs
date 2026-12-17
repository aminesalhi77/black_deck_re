namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SimpleCard : BaseElement
{
	[SerializeField]
	private DownloadImage cardIcon; //Field offset: 0x30
	[SerializeField]
	private Image heroFrameImage; //Field offset: 0x38
	[SerializeField]
	private GameObject cardRoot; //Field offset: 0x40
	[SerializeField]
	private EmptyCard emptyCard; //Field offset: 0x48
	private IDeckCard _deckCard; //Field offset: 0x50

	public SimpleCard() { }

	public void OnClickHandler() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

}

