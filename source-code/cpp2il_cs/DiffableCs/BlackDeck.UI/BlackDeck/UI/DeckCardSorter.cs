namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DeckCardSorter
{
	private const int Special5Value = -7; //Field offset: 0x0
	private const int SpecialShift = 1073741824; //Field offset: 0x0
	private const int DefaultSortIndex = -1; //Field offset: 0x0
	private const int LastValue = -2; //Field offset: 0x0
	private const int SpecialValue = -3; //Field offset: 0x0
	private const int Special2Value = -4; //Field offset: 0x0
	private const int Special3Value = -5; //Field offset: 0x0
	private const int Special4Value = -6; //Field offset: 0x0
	private const int UnitShift = 536870912; //Field offset: 0x0
	private const int EmptyValue = -8; //Field offset: 0x0
	private const int HeroShift = 134217728; //Field offset: 0x0
	private const int LastUnitShift = 268435456; //Field offset: 0x0
	private readonly Int32[] _sortValues; //Field offset: 0x10
	private readonly Int32[] _godsSortValues; //Field offset: 0x18
	private bool _isUnitTypeState; //Field offset: 0x20
	private IDeckCard _deckCard; //Field offset: 0x28
	private bool _isGods; //Field offset: 0x30
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x34

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DeckCardSorter() { }

	[CompilerGenerated]
	public int get_Index() { }

	public double GetGodsSortValue(GodsSortType sortType) { }

	public double GetSortValue(CardsSortType sortType) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	public void SetupSortingValues(DynamicElement<CardUI, ICardBase> dynamicElement, bool isUnitTypeState, IDeckCard upgradeDeckCard) { }

	public void SetupSortingValues(DynamicElement<SelectCard, IDeckCard> dynamicElement, bool isUnitTypeState) { }

	private void SetupSortingValues(int value) { }

	private void SetupSortingValuesCard(bool isInvertRarity = false) { }

}

