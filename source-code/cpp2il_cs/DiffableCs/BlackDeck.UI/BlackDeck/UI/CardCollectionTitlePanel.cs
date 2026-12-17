namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardCollectionTitlePanel : BaseElement
{
	[CompilerGenerated]
	private Action<Int32> OnSortChanged; //Field offset: 0x30
	[CompilerGenerated]
	private Action<CardFilter> OnFilterChanged; //Field offset: 0x38
	[SerializeField]
	private RectTransform filterButtonTransform; //Field offset: 0x40
	[SerializeField]
	private SwapStateButton cardSortButton; //Field offset: 0x48
	[SerializeField]
	private CardsSortSwitcherPopUp cardsSortSwitcherPopUp; //Field offset: 0x50
	[SerializeField]
	private GodsSortSwitcherPopUp godsSortSwitcherPopUp; //Field offset: 0x58
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x60
	[SerializeField]
	private FilterCardPopUp filterCardPopUp; //Field offset: 0x68
	[SerializeField]
	private TMP_Text unitsTitleText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text heroesTitleText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GameObject unitsAlert; //Field offset: 0x88
	[SerializeField]
	private GameObject heroesAlert; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject godsAlert; //Field offset: 0x98
	[SerializeField]
	private GameObject altarsAlert; //Field offset: 0xA0
	private bool _isGods; //Field offset: 0xA8
	private bool _isCardsCollection; //Field offset: 0xA9
	private CardsSortType _cardsSortType; //Field offset: 0xAC
	private GodsSortType _godsSortType; //Field offset: 0xB0
	private IFeatureGods _featureGods; //Field offset: 0xB8

	public event Action<CardFilter> OnFilterChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<Int32> OnSortChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public CardsSortType CardsSortType
	{
		 get { } //Length: 8
	}

	public bool IsFilter
	{
		 get { } //Length: 36
	}

	public CardCollectionTitlePanel() { }

	[CompilerGenerated]
	public void add_OnFilterChanged(Action<CardFilter> value) { }

	[CompilerGenerated]
	public void add_OnSortChanged(Action<Int32> value) { }

	private void FilterChanged(CardFilter cardFilter) { }

	public CardsSortType get_CardsSortType() { }

	public bool get_IsFilter() { }

	private void GodsSortChanged(int sortTypeValue) { }

	public virtual void OnCreate() { }

	private void OnFilterPopUpClose() { }

	public void OnFilterTap() { }

	private void OnGodsCardsChanged() { }

	private void OnSortSwitcherPopUpClose() { }

	public void OnSortTap() { }

	[CompilerGenerated]
	public void remove_OnFilterChanged(Action<CardFilter> value) { }

	[CompilerGenerated]
	public void remove_OnSortChanged(Action<Int32> value) { }

	public virtual void ResetElement() { }

	public void ResetFilters() { }

	public void SetInfoText(string info) { }

	public void Setup(CardsSortType cardsSortType = 0, bool isCardsCollection = false, bool isGods = false) { }

	private void SetupAlerts() { }

	private void SetupCardSortButton() { }

	private void SetupFilterButton() { }

	private void SortChanged(int sortTypeValue) { }

	public void TabSelected(int tabIndex) { }

	public void UpdateFilterSelectState() { }

}

