namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FilterArtifactPopUp : BasePopUp
{
	[NullableContext(0)]
	internal enum FilterAccessoriesSlot
	{
		All = 0,
		Ring = 1,
		Necklace = 2,
		Banner = 3,
	}

	[NullableContext(0)]
	internal enum FilterArtifactType
	{
		All = 0,
		Melee = 1,
		Ranged = 2,
	}

	[NullableContext(0)]
	internal enum FilterSetsSlot
	{
		All = 0,
		Sword = 1,
		Helmet = 2,
		Shield = 3,
		Gloves = 4,
		Chest = 5,
		Foot = 6,
	}

	[CompilerGenerated]
	private Action OnChanged; //Field offset: 0x60
	[SerializeField]
	private GameObject disableFilterState; //Field offset: 0x68
	[SerializeField]
	private GameObject setsState; //Field offset: 0x70
	[SerializeField]
	private GameObject accessoriesState; //Field offset: 0x78
	[SerializeField]
	private GameObject resetFiltersNormalState; //Field offset: 0x80
	[SerializeField]
	private GameObject resetFiltersDisabledState; //Field offset: 0x88
	[SerializeField]
	private TabsPanel setsTabs; //Field offset: 0x90
	[SerializeField]
	private TabsPanel accessoriesTabs; //Field offset: 0x98
	[SerializeField]
	private TabsPanel artifactTypeTabs; //Field offset: 0xA0
	[SerializeField]
	private TabsPanel fractionTabs; //Field offset: 0xA8
	[SerializeField]
	private TabsPanel rankTabs; //Field offset: 0xB0
	private bool _ignoreChanged; //Field offset: 0xB8

	public event Action OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FilterAccessoriesSlot AccessoriesSlot
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FilterArtifactType ArtifactType
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FractionType Fraction
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public bool IsFilter
	{
		 get { } //Length: 108
	}

	public int Rank
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FilterSetsSlot SetsSlot
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FilterArtifactPopUp() { }

	[CompilerGenerated]
	public void add_OnChanged(Action value) { }

	private void Changed() { }

	public FilterAccessoriesSlot get_AccessoriesSlot() { }

	public FilterArtifactType get_ArtifactType() { }

	public FractionType get_Fraction() { }

	public bool get_IsFilter() { }

	public int get_Rank() { }

	public FilterSetsSlot get_SetsSlot() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	public virtual void OnCreate() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	[CompilerGenerated]
	public void remove_OnChanged(Action value) { }

	public virtual void ResetElement() { }

	public void ResetFilters() { }

	public void set_AccessoriesSlot(FilterAccessoriesSlot value) { }

	public void set_ArtifactType(FilterArtifactType value) { }

	public void set_Fraction(FractionType value) { }

	public void set_Rank(int value) { }

	public void set_SetsSlot(FilterSetsSlot value) { }

	public void SetAccessoriesState(bool isAccessoriesState) { }

	public void Setup() { }

}

