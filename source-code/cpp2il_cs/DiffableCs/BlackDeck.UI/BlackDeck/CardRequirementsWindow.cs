namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CardRequirementsWindow : BaseWindowWithData<CardRequirementsWindowData>
{
	[SerializeField]
	private SelectCard selectedCard; //Field offset: 0x120
	[SerializeField]
	private SelectCard requirementsCard; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI description; //Field offset: 0x130
	private IDeckCard _selected; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardRequirementsWindow() { }

	public virtual WindowType get_WindowType() { }

	public void GoUpgradeClick() { }

	protected virtual void OnOpen() { }

}

