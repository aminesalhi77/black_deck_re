namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexCardsWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigCard, RarityType> <>9__25_5; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigCard, Int32> <>9__25_6; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RarityType <RefreshCardList>b__25_5(IConfigCard c) { }

		[NullableContext(0)]
		internal int <RefreshCardList>b__25_6(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public RarityType rarity; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		[NullableContext(0)]
		internal bool <RefreshCardList>b__7(IConfigCard c) { }

	}

	[SerializeField]
	private CodexFilterPopUp codexFilterPopUp; //Field offset: 0x118
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x120
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0x130
	[SerializeField]
	private TMP_Text cardCounterText; //Field offset: 0x138
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x140
	[SerializeField]
	private RectTransform container; //Field offset: 0x148
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x150
	private IFeatureCodex _featureCodex; //Field offset: 0x158
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x160
	private bool _isDirty; //Field offset: 0x168
	private FractionType _fraction; //Field offset: 0x16C
	private RarityType _selectedRarity; //Field offset: 0x170
	private AttackTypes _selectedAttackType; //Field offset: 0x174
	private CardTypes _selectedCardType; //Field offset: 0x178
	private int _tribe; //Field offset: 0x17C
	private readonly List<CodexCardCategoryHeader> _categoryHeaders; //Field offset: 0x180
	private readonly List<CodexCardsGrid> _categoryCards; //Field offset: 0x188
	private readonly string _cardsCountFormat; //Field offset: 0x190

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CodexCardsWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RefreshCardList>b__25_0(IConfigCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RefreshCardList>b__25_1(IConfigCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RefreshCardList>b__25_2(IConfigCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RefreshCardList>b__25_3(IConfigCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RefreshCardList>b__25_4(IConfigCard c) { }

	public virtual WindowType get_WindowType() { }

	private void OnAttackTypeChanged(AttackTypes attackType) { }

	private void OnCardTribeChanged(int tribeId) { }

	private void OnCardTypeChanged(CardTypes cardType) { }

	public void OnFilterButtonTap() { }

	private void OnFilterPopUpClose() { }

	private void OnRarityChanged(RarityType rarity) { }

	private void OnResetFiltersClicked() { }

	private void RefreshCardCounters() { }

	private void RefreshCardList() { }

	protected virtual void ResetWindow() { }

	private void SetDirty() { }

	public void Setup(FractionType fraction) { }

	private void SetupFilterButton() { }

	private void Update() { }

}

