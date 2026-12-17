namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class BaseCardUpgradeWindow : BaseWindowWithData<CardUpgradeWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CardUI, Boolean> <>9__27_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<CardUI, IDeckCard> <>9__27_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__34_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__35_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<ICardBase, Boolean> <>9__39_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<ICardBase, String> <>9__39_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<ICardBase, ICardBase> <>9__39_2; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnCardTap>b__34_0(IBaseWindow w) { }

		[NullableContext(0)]
		internal bool <OnCardUnselectTap>b__35_0(IBaseWindow w) { }

		[NullableContext(0)]
		internal bool <SelectCardNext>b__27_0(CardUI c) { }

		[NullableContext(0)]
		internal IDeckCard <SelectCardNext>b__27_1(CardUI c) { }

		[NullableContext(0)]
		internal bool <SelectCards>b__39_0(ICardBase c) { }

		[NullableContext(0)]
		internal string <SelectCards>b__39_1(ICardBase c) { }

		[NullableContext(0)]
		internal ICardBase <SelectCards>b__39_2(ICardBase c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public BaseCardUpgradeWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x18
		[Nullable(0)]
		public CardDynamicElement cardElement; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<CardDynamicElement> onComplete; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<CardDynamicElement> <>9__1; //Field offset: 0x30

		public <>c__DisplayClass21_0() { }

		internal void <CheckCard>b__0() { }

		internal void <CheckCard>b__1(CardDynamicElement element) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public BaseCardUpgradeWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x18
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20

		public <>c__DisplayClass22_0() { }

		internal void <CheckEquipments>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public BaseCardUpgradeWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x18
		[Nullable(0)]
		public CardDynamicElement cardElement; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<CardDynamicElement> onComplete; //Field offset: 0x28

		public <>c__DisplayClass23_0() { }

		internal void <CheckFoil>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<CardDynamicElement> onComplete; //Field offset: 0x10
		[Nullable(0)]
		public CardDynamicElement cardElement; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal void <CheckCardSkins>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public BaseCardUpgradeWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CardDynamicElement card; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <SelectCardNext>b__2() { }

	}

	[SerializeField]
	protected TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	protected ScrollRect scrollRect; //Field offset: 0x128
	[SerializeField]
	protected SelectedPanel selectedPanel; //Field offset: 0x130
	[SerializeField]
	protected CardCollectionPanel cardCollectionPanel; //Field offset: 0x138
	[SerializeField]
	protected CardCollectionTitlePanel cardCollectionTitlePanel; //Field offset: 0x140
	[SerializeField]
	protected FilterUpgradeCardPopUp filterUpgradeCardPopUp; //Field offset: 0x148
	protected IFeatureCardSkins FeatureCardSkins; //Field offset: 0x150
	protected IFeatureDecks FeatureDecks; //Field offset: 0x158
	protected IFeatureCardCollection FeatureCardCollection; //Field offset: 0x160
	protected IFeatureEquipmentCollection FeatureEquipmentCollection; //Field offset: 0x168
	protected IFeatureFoil FeatureFoil; //Field offset: 0x170
	protected IFeatureFuse FeatureFuse; //Field offset: 0x178
	[Nullable(2)]
	protected IDeckCard DeckCard; //Field offset: 0x180

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	protected BaseCardUpgradeWindow() { }

	private void CheckCard(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete) { }

	private void CheckCardSkins(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete) { }

	private void CheckEquipments(IDeckCard card, Action onComplete) { }

	private void CheckFoil(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnCardDestroyed(string id) { }

	private void OnCardsChanged() { }

	private void OnCardTap(CardUI cardUi) { }

	private void OnCardUnselectTap(CardUI cardUi) { }

	private void OnDeckChanged(string changedDeckId) { }

	private void OnFilterChanged(CardFilter cardFilter) { }

	private void OnFilterUpgradeCardChanged(FilterUpgradeType filterUpgradeType) { }

	protected virtual void OnOpen() { }

	private void OnUpdateScroll() { }

	public virtual void OnVisible() { }

	private void ResetCardFoil(IDeckCard card, CardDynamicElement cardElement, Action<CardDynamicElement> onComplete) { }

	protected virtual void ResetWindow() { }

	private void RestoreMergeResources() { }

	protected override void SelectCard(CardDynamicElement card) { }

	private void SelectCardNext(CardDynamicElement card) { }

	private void SelectCards() { }

	private void SelectUnselectCard(ICardBase cardBase, bool isCollection, CardUI tappedCard) { }

	protected override void SetSelectedCard(ICardBase card, bool isSelected, CardUI tappedCard = null) { }

	protected override void SetSelectedCard(CardDynamicElement card, bool isSelected, CardUI tappedCard = null) { }

	private void UnEquipAllEquipment(IDeckCard card, Action onComplete) { }

}

