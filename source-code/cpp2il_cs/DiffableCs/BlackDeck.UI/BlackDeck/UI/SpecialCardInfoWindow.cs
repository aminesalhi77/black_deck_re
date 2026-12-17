namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SpecialCardInfoWindow : BaseWindow
{
	[Header("Unique")]
	[SerializeField]
	private TextMeshProUGUI textLabel; //Field offset: 0x118
	[SerializeField]
	private TextMeshProUGUI textInfo; //Field offset: 0x120
	[SerializeField]
	[Space]
	private CardFakeUI cardFakeUI; //Field offset: 0x128

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SpecialCardInfoWindow() { }

	public virtual WindowType get_WindowType() { }

	public void OnCloseButtonClick() { }

	protected virtual void ResetWindow() { }

	public void Set(IFeatureCardCollection featureCardCollection, IDeckCard deckCard) { }

}

