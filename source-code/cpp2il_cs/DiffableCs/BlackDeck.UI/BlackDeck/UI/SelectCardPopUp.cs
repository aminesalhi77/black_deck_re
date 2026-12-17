namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SelectCardPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ScrollToCard>b__39_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		[Nullable(0)]
		public SelectCard card; //Field offset: 0x10
		[Nullable(0)]
		public SelectCardPopUp <>4__this; //Field offset: 0x18

		public <>c__DisplayClass32_0() { }

		internal void <OnCardSelected>g__SelectCardAction|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public SelectCardPopUp <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public SelectCard card; //Field offset: 0x18
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20

		public <>c__DisplayClass33_0() { }

		internal void <CheckCard>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public SelectCardPopUp <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public SelectCard card; //Field offset: 0x18
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20

		public <>c__DisplayClass34_0() { }

		internal void <CheckEquipments>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public SelectCardPopUp <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public SelectCard card; //Field offset: 0x18
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20

		public <>c__DisplayClass35_0() { }

		internal void <CheckFoil>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass53_0() { }

		[NullableContext(0)]
		internal bool <OnCardDestroyed>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <ScrollToCard>d__39 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SelectCardPopUp <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private Enumerator<DynamicElement<SelectCard, IDeckCard>> <>7__wrap1; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <ScrollToCard>d__39(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x118
	[SerializeField]
	private SelectCardDynamicGrid selectCardDynamicGrid; //Field offset: 0x120
	[SerializeField]
	private SwapStateButton cardSortButton; //Field offset: 0x128
	[SerializeField]
	private CardsSortSwitcherPopUp cardsSortSwitcherPopUp; //Field offset: 0x130
	[SerializeField]
	private FilterSparringPitCardPopUp filterSparringPitCardPopUp; //Field offset: 0x138
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x140
	[SerializeField]
	private SwapStateButton confirmButton; //Field offset: 0x148
	[SerializeField]
	[Space]
	private Vector2 useExpCardSpacing; //Field offset: 0x150
	[SerializeField]
	private Vector2 onlyCardSpacing; //Field offset: 0x158
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x160
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x168
	private IFeatureDecks _featureDecks; //Field offset: 0x170
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x178
	private IFeatureFoil _featureFoil; //Field offset: 0x180
	private IDeckCard _deckCard; //Field offset: 0x188
	private CardsSortType _cardsSortType; //Field offset: 0x190
	private Action<IDeckCard> _confirmTap; //Field offset: 0x198
	private Predicate<IDeckCard> _selectRules; //Field offset: 0x1A0
	private Action<IDeckCard> _notRuleCardSelect; //Field offset: 0x1A8
	private bool _isCanSelectCardWithArtifacts; //Field offset: 0x1B0
	private List<IDeckCard> _cards; //Field offset: 0x1B8
	private CardFilter _cardFilter; //Field offset: 0x1C0
	private SelectCardPopupSource _setupSource; //Field offset: 0x1D4

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SelectCardPopUp() { }

	private void ApplyFilters() { }

	private void CheckCard(SelectCard card, Action onComplete) { }

	private void CheckEquipments(SelectCard card, Action onComplete) { }

	private void CheckFoil(SelectCard card, Action onComplete) { }

	private void CheckInUseCards() { }

	public virtual WindowType get_WindowType() { }

	private void OnCardDestroyed(string id) { }

	private void OnCardSelected(SelectCard card) { }

	private void OnCardSelected(IDeckCard cardData) { }

	private void OnCardTypeChanged(CardTypes cardType) { }

	protected virtual void OnClose() { }

	public void OnConfirmTap() { }

	public virtual void OnCreate() { }

	private void OnDeckChanged(string changedDeckId) { }

	private void OnFilterChanged(CardFilter cardFilter) { }

	private void OnFilterPopUpClose() { }

	public void OnFilterTap() { }

	private void OnSelectedEvent(int sortTypeValue) { }

	private void OnSortSwitcherPopUpClose() { }

	public void OnSortTap() { }

	private void ResetCardFoil(SelectCard card, Action onComplete) { }

	protected virtual void ResetWindow() { }

	[IteratorStateMachine(typeof(<ScrollToCard>d__39))]
	private IEnumerator ScrollToCard() { }

	private void SetSelectedCard() { }

	public void Setup(IDeckCard deckCard, Predicate<IDeckCard> predicate, Action<IDeckCard> confirmTap, Predicate<IDeckCard> selectRules, Action<IDeckCard> notRuleCardSelect, SelectCardPopupSource setupSource, bool isUseMaxState = true, bool autoScroll = true, bool isCanSelectCardWithArtifacts = true, bool isUseCardExpSlider = true, bool isShowSortButton = true) { }

	private void SetupCardSortButton() { }

	private void SetupFilterButton() { }

	private void SortCards() { }

	private int SortComparison(DynamicElement<SelectCard, IDeckCard> item1, DynamicElement<SelectCard, IDeckCard> item2) { }

	private void UnEquipAllEquipment(SelectCard card, Action onComplete) { }

}

