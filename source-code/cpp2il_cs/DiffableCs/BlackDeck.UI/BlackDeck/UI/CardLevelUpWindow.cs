namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardLevelUpWindow : BaseCardUpgradeWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CardUI, Boolean> <>9__23_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<CardUI, ICardBase> <>9__23_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<CardUI, Boolean> <>9__29_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<CardUI, ICardBase> <>9__29_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<ICardBase, RarityType> <>9__31_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnFastSacrificeUndoTap>b__23_0(CardUI cardUi) { }

		[NullableContext(0)]
		internal ICardBase <OnFastSacrificeUndoTap>b__23_1(CardUI cardUi) { }

		[NullableContext(0)]
		internal RarityType <UpdatePossibleSacrifices>b__31_0(ICardBase c) { }

		[NullableContext(0)]
		internal bool <UpdateSelectedCard>b__29_0(CardUI c) { }

		[NullableContext(0)]
		internal ICardBase <UpdateSelectedCard>b__29_1(CardUI c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		[Nullable(0)]
		public CardLevelUpWindow <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<ICardBase> sacrifice; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal void <FastSacrificeTap>b__0() { }

		internal void <FastSacrificeTap>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public CardLevelUpWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CardDynamicElement card; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <SelectCard>b__0() { }

		internal void <SelectCard>b__1() { }

	}

	[SerializeField]
	[Space]
	private RectTransform maxLevelPanel; //Field offset: 0x188
	[SerializeField]
	private TMP_Text maxLevelText; //Field offset: 0x190
	[SerializeField]
	private RectTransform autoSacrificeRect; //Field offset: 0x198
	[SerializeField]
	private GameObject autoSacrificeAlert; //Field offset: 0x1A0
	[SerializeField]
	private GameObject autoSacrificeState; //Field offset: 0x1A8
	[SerializeField]
	private GameObject autoSacrificeUndoState; //Field offset: 0x1B0
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0x1B8
	private IFeatureFastSacrifice _featureFastSacrifice; //Field offset: 0x1C0
	private IFeatureCardLevelCap _featureCardLevelCap; //Field offset: 0x1C8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1D0
	private IFeatureSettings _featureSettings; //Field offset: 0x1D8
	private List<ICardBase> _cards; //Field offset: 0x1E0
	private List<ICardBase> _resources; //Field offset: 0x1E8
	private List<ICardBase> _selected; //Field offset: 0x1F0
	private IReadOnlyList<ICardBase> _possibleSacrifices; //Field offset: 0x1F8

	public CardLevelUpWindow() { }

	[CompilerGenerated]
	[DebuggerHidden]
	private void <>n__0(CardDynamicElement card) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void FastSacrificeTap(IReadOnlyList<ICardBase> sacrifice, bool isCheckWarningPopUps = true) { }

	private int GetSacrificeCount(IEnumerable<ICardBase> cards) { }

	private void OnCardLevelUp(IDataEventCardLevelUp dataEventCardLevelUp) { }

	public virtual void OnCreate() { }

	public void OnFastSacrificeSettingsTap() { }

	public void OnFastSacrificeTap() { }

	public void OnFastSacrificeUndoTap() { }

	public void OnMaxLevelPanelTap() { }

	protected virtual void OnOpen() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	protected virtual void SelectCard(CardDynamicElement card) { }

	protected virtual void SetSelectedCard(CardDynamicElement card, bool isSelected, CardUI tappedCard = null) { }

	protected virtual void SetSelectedCard(ICardBase card, bool isSelected, CardUI tappedCard = null) { }

	private void UpdatePossibleSacrifices() { }

	private void UpdateSelectedCard(ICardBase card, bool isSelected) { }

}

