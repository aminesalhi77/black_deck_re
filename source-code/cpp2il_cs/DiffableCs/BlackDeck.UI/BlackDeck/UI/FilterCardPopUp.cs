namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FilterCardPopUp : BasePopUp
{
	[NullableContext(0)]
	internal enum FilterAttackType
	{
		All = 0,
		Melee = 1,
		Ranged = 2,
	}

	[CompilerGenerated]
	private Action<CardFilter> OnChanged; //Field offset: 0x60
	[SerializeField]
	private GameObject disableFilterState; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject resetFiltersNormalState; //Field offset: 0x70
	[SerializeField]
	private GameObject resetFiltersDisabledState; //Field offset: 0x78
	[SerializeField]
	[Space]
	private TabsPanel attackTypeTabs; //Field offset: 0x80
	[SerializeField]
	private TabsPanel fractionTabs; //Field offset: 0x88
	[SerializeField]
	private TabsPanel rankTabs; //Field offset: 0x90
	[SerializeField]
	private TribesTabsPanel tribesTabs; //Field offset: 0x98
	private Vector2 _startAnchorMin; //Field offset: 0xA0
	private Vector2 _startAnchorMax; //Field offset: 0xA8
	private Vector2 _startPivot; //Field offset: 0xB0
	private Vector2 _startAnchoredPosition; //Field offset: 0xB8
	private bool _isStartSavePosition; //Field offset: 0xC0
	private bool _ignoreChanged; //Field offset: 0xC1

	public event Action<CardFilter> OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FilterAttackType AttackType
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FractionType Fraction
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public override bool IsFilter
	{
		 get { } //Length: 92
	}

	public int Rank
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public int TribeId
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FilterCardPopUp() { }

	[CompilerGenerated]
	public void add_OnChanged(Action<CardFilter> value) { }

	private void Changed() { }

	public FilterAttackType get_AttackType() { }

	public FractionType get_Fraction() { }

	public override bool get_IsFilter() { }

	public int get_Rank() { }

	public int get_TribeId() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	protected override void OnChangedInvoke() { }

	public virtual void OnCreate() { }

	public void OnResetFiltersClick() { }

	protected void OnTabSelected(TabInfo tabInfo) { }

	[CompilerGenerated]
	public void remove_OnChanged(Action<CardFilter> value) { }

	public virtual void ResetElement() { }

	public void ResetFilters() { }

	public void set_AttackType(FilterAttackType value) { }

	public void set_Fraction(FractionType value) { }

	public void set_Rank(int value) { }

	public void set_TribeId(int value) { }

	public override void Setup() { }

	protected override void SilentResetFilters() { }

}

