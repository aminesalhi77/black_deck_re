namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FoilCardIcon : BaseElement
{
	private const string LevelFormat = "+{0}"; //Field offset: 0x0
	[SerializeField]
	private GameObject normalState; //Field offset: 0x30
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TMP_Text levelText; //Field offset: 0x40

	public FoilCardIcon() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

}

