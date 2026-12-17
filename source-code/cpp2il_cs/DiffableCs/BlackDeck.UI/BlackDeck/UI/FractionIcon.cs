namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FractionIcon : BaseElement
{
	[SerializeField]
	private DownloadImage fractionIcon; //Field offset: 0x30
	[SerializeField]
	private InfoElement fractionInfo; //Field offset: 0x38
	[SerializeField]
	[Space]
	private bool clickable; //Field offset: 0x40

	public FractionIcon() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

	public void Setup(FractionType fractionType) { }

}

