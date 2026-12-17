namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransitionCardInfo : BaseElement
{
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x30
	[SerializeField]
	private PanelCardRarity rarityFrame; //Field offset: 0x38
	private IConfigCard _cardConfig; //Field offset: 0x40
	private IDeckCard _deckCard; //Field offset: 0x48

	public TransitionCardInfo() { }

	public void OnCardClick() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard cardConfig) { }

}

