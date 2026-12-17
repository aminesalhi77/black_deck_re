namespace BlackDeck.UI;

public class DeckCardSorter
{
	private readonly int[] _sortValues;

	private readonly int[] _godsSortValues;

	private const int DefaultSortIndex = -1;

	private const int LastValue = -2;

	private const int SpecialValue = -3;

	private const int Special2Value = -4;

	private const int Special3Value = -5;

	private const int Special4Value = -6;

	private const int Special5Value = -7;

	private const int EmptyValue = -8;

	private const int HeroShift = 134217728;

	private const int LastUnitShift = 268435456;

	private const int UnitShift = 536870912;

	private const int SpecialShift = 1073741824;

	private bool _isUnitTypeState;

	private IDeckCard _deckCard;

	private bool _isGods;

	public int Index { get; set; }

	public void SetupSortingValues(DynamicElement<CardUI, ICardBase> dynamicElement, bool isUnitTypeState, IDeckCard upgradeDeckCard)
	{
	}

	public void SetupSortingValues(DynamicElement<SelectCard, IDeckCard> dynamicElement, bool isUnitTypeState)
	{
	}

	public double GetSortValue(DataTypes.CardsSortType sortType)
	{
		return 0.0;
	}

	public double GetGodsSortValue(DataTypes.GodsSortType sortType)
	{
		return 0.0;
	}

	private void SetupSortingValuesCard(bool isInvertRarity = false)
	{
	}

	private void SetupSortingValues(int value)
	{
	}
}
