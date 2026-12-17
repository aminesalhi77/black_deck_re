namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexFilterPopUp : BasePopUp
{
	[CompilerGenerated]
	private Action<RarityType> OnRarityChanged; //Field offset: 0x60
	[CompilerGenerated]
	private Action<AttackTypes> OnAttackTypeChanged; //Field offset: 0x68
	[CompilerGenerated]
	private Action<CardTypes> OnCardTypeChanged; //Field offset: 0x70
	[CompilerGenerated]
	private Action<Int32> OnCardTribeChanged; //Field offset: 0x78
	[CompilerGenerated]
	private Action OnResetFiltersClicked; //Field offset: 0x80
	[SerializeField]
	private SwapStateButton resetFiltersButton; //Field offset: 0x88
	[SerializeField]
	private GameObject disableFilterState; //Field offset: 0x90
	[SerializeField]
	[Space]
	private RarityFilterButtonData[] rarityFilterButtons; //Field offset: 0x98
	[SerializeField]
	private AttackFilterButtonData[] attackFilterButtons; //Field offset: 0xA0
	[SerializeField]
	private CardFilterButtonData[] cardFilterButtons; //Field offset: 0xA8
	[SerializeField]
	private TribesTabsPanel tribesTabs; //Field offset: 0xB0
	private RarityType _selectedRarity; //Field offset: 0xB8
	private CardTypes _selectedCardType; //Field offset: 0xBC
	private AttackTypes _selectedAttackType; //Field offset: 0xC0

	public event Action<AttackTypes> OnAttackTypeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<Int32> OnCardTribeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<CardTypes> OnCardTypeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<RarityType> OnRarityChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action OnResetFiltersClicked
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool IsFilterActive
	{
		 get { } //Length: 76
	}

	public CodexFilterPopUp() { }

	[CompilerGenerated]
	public void add_OnAttackTypeChanged(Action<AttackTypes> value) { }

	[CompilerGenerated]
	public void add_OnCardTribeChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void add_OnCardTypeChanged(Action<CardTypes> value) { }

	[CompilerGenerated]
	public void add_OnRarityChanged(Action<RarityType> value) { }

	[CompilerGenerated]
	public void add_OnResetFiltersClicked(Action value) { }

	public bool get_IsFilterActive() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	public void OnAttackTypeButtonClick(SwapStateButton button) { }

	public void OnCardTypeButtonClick(SwapStateButton button) { }

	public virtual void OnCreate() { }

	protected void OnDestroy() { }

	public void OnRarityButtonClick(SwapStateButton button) { }

	public void OnResetFiltersClick() { }

	private void OnTribesFilterChanged(TabInfo tabInfo) { }

	[CompilerGenerated]
	public void remove_OnAttackTypeChanged(Action<AttackTypes> value) { }

	[CompilerGenerated]
	public void remove_OnCardTribeChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void remove_OnCardTypeChanged(Action<CardTypes> value) { }

	[CompilerGenerated]
	public void remove_OnRarityChanged(Action<RarityType> value) { }

	[CompilerGenerated]
	public void remove_OnResetFiltersClicked(Action value) { }

	public virtual void ResetElement() { }

	public void Setup(RarityType selectedRarity, AttackTypes selectedAttackType, CardTypes selectedCardType, int tribe) { }

	private void SetupAttackFilterButtons() { }

	private void SetupCardFilterButtons() { }

	private void SetupRarityFilterButtons() { }

	private void SetupResetFilterButton() { }

}

