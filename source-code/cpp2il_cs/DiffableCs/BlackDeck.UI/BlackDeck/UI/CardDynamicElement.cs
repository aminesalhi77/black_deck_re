namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardDynamicElement : DynamicElement<CardUI, ICardBase>
{
	private IFeatureDecks _featureDecks; //Field offset: 0x40
	private readonly IDeckCard _upgradeDeckCard; //Field offset: 0x48
	private readonly bool _isUnitTypeState; //Field offset: 0x50
	private bool _isSelected; //Field offset: 0x51
	private bool _isUsedInDecksState; //Field offset: 0x52
	private bool _isUsedInDecksNumbersState; //Field offset: 0x53
	private bool _isHideState; //Field offset: 0x54
	private CardDisabledState _disabledState; //Field offset: 0x58
	private string _disabledOtherFaction; //Field offset: 0x60
	private List<String> _usedInDecksNumbers; //Field offset: 0x68
	private readonly DeckCardSorter _deckCardSorter; //Field offset: 0x70
	private string _tutorialOverrideId; //Field offset: 0x78
	private int _selectDeckNumber; //Field offset: 0x80

	public CardDisabledState DisabledState
	{
		 get { } //Length: 104
	}

	public bool IsSelectedState
	{
		 get { } //Length: 116
	}

	public DeckCardSorter Sorter
	{
		 get { } //Length: 8
	}

	public string TutorialOverrideId
	{
		 get { } //Length: 8
	}

	public CardDynamicElement(bool isUnitTypeState, IDeckCard upgradeDeckCard) { }

	public void AddRemoveUsedInDeck(bool isAdd, string deckId = null) { }

	private void AddToDeck(string deckId = null) { }

	public CardDisabledState get_DisabledState() { }

	public bool get_IsSelectedState() { }

	public DeckCardSorter get_Sorter() { }

	public string get_TutorialOverrideId() { }

	public bool IsUsedInAnyDeck() { }

	protected virtual void OnResetView(CardUI cardUi) { }

	protected virtual void OnSetupView(CardUI cardUi) { }

	private void RemovedFromDeck(string deckId = null) { }

	public void ResetUsedInDeck(bool isResetVisible = true) { }

	public void SetDisabledOtherFaction(string disabledOtherFaction) { }

	public void SetDisabledState(CardDisabledState state) { }

	public void SetHide(bool isHideState) { }

	public void SetSelectDeckNumber(int selectDeckNumber) { }

	public void SetSelectedState(bool isSelected) { }

	public void SetTutorialOverrideId(string tutorialOverrideId) { }

	public virtual void Setup(ICardBase controller, string category = "") { }

	private void SetUsedInDecksNumbersState(bool isUsedInDecksNumbersState) { }

	private void SetUsedInDecksState(bool isUsedInDecksState) { }

	public void UpdateUsedInDecks(bool isVisibleNumbers = true) { }

}

