namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SelectCardDynamicElement : DynamicElement<SelectCard, IDeckCard>
{
	private bool _isSelected; //Field offset: 0x3C
	private bool _isMaxLevelState; //Field offset: 0x3D
	private bool _isUseCardExpSlider; //Field offset: 0x3E
	private readonly DeckCardSorter _deckCardSorter; //Field offset: 0x40
	private CardDisabledState _disabledState; //Field offset: 0x48

	public CardDisabledState DisabledState
	{
		 get { } //Length: 112
	}

	public bool IsMaxLevelState
	{
		 get { } //Length: 188
	}

	public bool IsSelectedState
	{
		 get { } //Length: 8
	}

	public DeckCardSorter Sorter
	{
		 get { } //Length: 8
	}

	public SelectCardDynamicElement(bool isMaxLevelState, bool isUseCardExpSlider = true) { }

	public CardDisabledState get_DisabledState() { }

	public bool get_IsMaxLevelState() { }

	public bool get_IsSelectedState() { }

	public DeckCardSorter get_Sorter() { }

	protected virtual void OnResetView(SelectCard view) { }

	protected virtual void OnSetupView(SelectCard view) { }

	public void SetDisabledState(CardDisabledState state) { }

	public void SetSelectedState(bool isSelected) { }

	public virtual void Setup(IDeckCard controller, string category = "") { }

}

