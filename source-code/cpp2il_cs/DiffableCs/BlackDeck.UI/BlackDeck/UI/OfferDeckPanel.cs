namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class OfferDeckPanel : BaseElement
{
	[SerializeField]
	private GameObject deckPanel; //Field offset: 0x30
	[SerializeField]
	private TMP_Text deckNameText; //Field offset: 0x38
	[SerializeField]
	private RectTransform contentRect; //Field offset: 0x40
	[SerializeField]
	private List<ArtifactOfferCardUI> cards; //Field offset: 0x48

	public OfferDeckPanel() { }

	public virtual void ResetElement() { }

	public void Setup() { }

}

