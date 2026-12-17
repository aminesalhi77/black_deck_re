namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonFilterCardPopUp : BasePopUp
{
	[NullableContext(0)]
	internal struct FilterChanges
	{
		[CompilerGenerated]
		private readonly ValueTuple<Int32, Int32> <QuantityValues>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly RarityType <RarityType>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly CardTypes <CardType>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private readonly FractionType <Fraction>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <Tribe>k__BackingField; //Field offset: 0x14

		public CardTypes CardType
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public FractionType Fraction
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public ValueTuple<Int32, Int32> QuantityValues
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public RarityType RarityType
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public int Tribe
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public FilterChanges(ValueTuple<Int32, Int32> quantityValues, RarityType rarityType, CardTypes cardType, FractionType fraction, int tribe) { }

		[CompilerGenerated]
		[IsReadOnly]
		public CardTypes get_CardType() { }

		[CompilerGenerated]
		[IsReadOnly]
		public FractionType get_Fraction() { }

		[CompilerGenerated]
		[IsReadOnly]
		public ValueTuple<Int32, Int32> get_QuantityValues() { }

		[CompilerGenerated]
		[IsReadOnly]
		public RarityType get_RarityType() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_Tribe() { }

	}

	[CompilerGenerated]
	private Action<FilterChanges> OnChanged; //Field offset: 0x60
	[SerializeField]
	private GameObject disableFilterState; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject resetFiltersNormalState; //Field offset: 0x70
	[SerializeField]
	private GameObject resetFiltersDisabledState; //Field offset: 0x78
	[SerializeField]
	[Space]
	private TabsPanel quantityTabs; //Field offset: 0x80
	[SerializeField]
	private TabsPanel rarityTabs; //Field offset: 0x88
	[SerializeField]
	private TabsPanel typeTabs; //Field offset: 0x90
	[SerializeField]
	private TabsPanel fractionTabs; //Field offset: 0x98
	[SerializeField]
	private TribesTabsPanel tribesTabs; //Field offset: 0xA0
	private Vector2 _startAnchorMin; //Field offset: 0xA8
	private Vector2 _startAnchorMax; //Field offset: 0xB0
	private Vector2 _startPivot; //Field offset: 0xB8
	private Vector2 _startAnchoredPosition; //Field offset: 0xC0
	private bool _isStartSavePosition; //Field offset: 0xC8
	private readonly Vector3[] _corners; //Field offset: 0xD0
	private bool _ignoreChanged; //Field offset: 0xD8

	public event Action<FilterChanges> OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public CardTypes CardType
	{
		 get { } //Length: 32
		 set { } //Length: 144
	}

	public FractionType Fraction
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public override bool IsFilter
	{
		 get { } //Length: 116
	}

	public int Quantity
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public RarityType RarityType
	{
		 get { } //Length: 40
		 set { } //Length: 140
	}

	public int Tribe
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FragmentSummonFilterCardPopUp() { }

	[CompilerGenerated]
	public void add_OnChanged(Action<FilterChanges> value) { }

	private void Changed() { }

	public CardTypes get_CardType() { }

	public FractionType get_Fraction() { }

	public override bool get_IsFilter() { }

	public int get_Quantity() { }

	public RarityType get_RarityType() { }

	public int get_Tribe() { }

	[NullableContext(0)]
	public ValueTuple<Int32, Int32> GetQuantityValues() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	protected override void OnChangedInvoke() { }

	public virtual void OnCreate() { }

	public void OnResetFiltersClick() { }

	protected void OnTabSelected(TabInfo tabInfo) { }

	[CompilerGenerated]
	public void remove_OnChanged(Action<FilterChanges> value) { }

	public virtual void ResetElement() { }

	public void ResetFilters() { }

	public void set_CardType(CardTypes value) { }

	public void set_Fraction(FractionType value) { }

	public void set_Quantity(int value) { }

	public void set_RarityType(RarityType value) { }

	public void set_Tribe(int value) { }

	public override void Setup() { }

	protected override void SilentResetFilters() { }

}

