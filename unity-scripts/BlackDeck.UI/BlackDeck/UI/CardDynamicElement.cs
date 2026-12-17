using System.Collections.Generic;

namespace BlackDeck.UI;

public class CardDynamicElement : DynamicElement<CardUI, ICardBase>
{
	private IFeatureDecks _featureDecks;

	private readonly IDeckCard _upgradeDeckCard;

	private readonly bool _isUnitTypeState;

	private bool _isSelected;

	private bool _isUsedInDecksState;

	private bool _isUsedInDecksNumbersState;

	private bool _isHideState;

	private CardDisabledState _disabledState;

	private string _disabledOtherFaction;

	private List<string> _usedInDecksNumbers;

	private readonly DeckCardSorter _deckCardSorter;

	private string _tutorialOverrideId;

	private int _selectDeckNumber;

	public bool IsSelectedState => false;

	public CardDisabledState DisabledState => CardDisabledState.None;

	public DeckCardSorter Sorter => null;

	public string TutorialOverrideId => null;

	public CardDynamicElement(bool isUnitTypeState, IDeckCard upgradeDeckCard)
	{
	}

	public override void Setup(ICardBase controller, string category = "")
	{
	}

	protected override void OnSetupView(CardUI cardUi)
	{
	}

	protected override void OnResetView(CardUI cardUi)
	{
	}

	public void SetSelectedState(bool isSelected)
	{
	}

	public void SetDisabledState(CardDisabledState state)
	{
	}

	public void SetDisabledOtherFaction(string disabledOtherFaction)
	{
	}

	public void AddRemoveUsedInDeck(bool isAdd, string deckId = null)
	{
	}

	public void UpdateUsedInDecks(bool isVisibleNumbers = true)
	{
	}

	public void ResetUsedInDeck(bool isResetVisible = true)
	{
	}

	public void SetHide(bool isHideState)
	{
	}

	public void SetTutorialOverrideId(string tutorialOverrideId)
	{
	}

	public bool IsUsedInAnyDeck()
	{
		return false;
	}

	private void AddToDeck(string deckId = null)
	{
	}

	private void RemovedFromDeck(string deckId = null)
	{
	}

	private void SetUsedInDecksState(bool isUsedInDecksState)
	{
	}

	private void SetUsedInDecksNumbersState(bool isUsedInDecksNumbersState)
	{
	}

	public void SetSelectDeckNumber(int selectDeckNumber)
	{
	}
}
