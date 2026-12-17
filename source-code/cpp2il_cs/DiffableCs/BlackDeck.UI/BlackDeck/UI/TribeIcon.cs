namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TribeIcon : BaseElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	private IDeckCard _deckCard; //Field offset: 0x38

	public TribeIcon() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

}

