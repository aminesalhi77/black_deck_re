namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkinInfoPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup selfCanvasGroup; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup notificationCanvasGroup; //Field offset: 0x38
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x40
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x48

	public CardSkinInfoPanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode) { }

}

