namespace BlackDeck.UI;

public class SelectCardDynamicElement : DynamicElement<SelectCard, IDeckCard>
{
	private bool _isSelected;

	private bool _isMaxLevelState;

	private bool _isUseCardExpSlider;

	private readonly DeckCardSorter _deckCardSorter;

	private CardDisabledState _disabledState;

	public bool IsSelectedState => false;

	public bool IsMaxLevelState => false;

	public DeckCardSorter Sorter => null;

	public CardDisabledState DisabledState => CardDisabledState.None;

	public SelectCardDynamicElement(bool isMaxLevelState, bool isUseCardExpSlider = true)
	{
	}

	public override void Setup(IDeckCard controller, string category = "")
	{
	}

	protected override void OnSetupView(SelectCard view)
	{
	}

	protected override void OnResetView(SelectCard view)
	{
	}

	public void SetSelectedState(bool isSelected)
	{
	}

	public void SetDisabledState(CardDisabledState state)
	{
	}
}
