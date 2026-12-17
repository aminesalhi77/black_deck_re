namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactsWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<IDataModelEquipment> <>9__63_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigSetEquipment, Boolean> <>9__94_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigSetEquipment, Boolean> <>9__94_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<SetTitle, Boolean> <>9__99_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int <OnCreate>b__63_0(IDataModelEquipment a, IDataModelEquipment b) { }

		[NullableContext(0)]
		internal bool <OnSetItemTap>b__94_1(IConfigSetEquipment s) { }

		[NullableContext(0)]
		internal bool <OnSetItemTap>b__94_2(IConfigSetEquipment s) { }

		[NullableContext(0)]
		internal bool <UpdateArrows>b__99_0(SetTitle setTitle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		public FractionType cardFraction; //Field offset: 0x10

		public <>c__DisplayClass86_0() { }

		[NullableContext(0)]
		internal bool <CreateAccessories>b__0(IConfigSetEquipment s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass88_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public DynamicElement<SetItemSlot, IDataModelEquipment> dynamicElement; //Field offset: 0x10

		public <>c__DisplayClass88_0() { }

		[NullableContext(0)]
		internal bool <RefreshElementsState>b__0(IDataModelEquipment i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass94_0
	{
		[Nullable(0)]
		public SetItemSlot slot; //Field offset: 0x10

		public <>c__DisplayClass94_0() { }

		[NullableContext(0)]
		internal bool <OnSetItemTap>b__0(DynamicElement<SetItemSlot, IDataModelEquipment> e) { }

	}

	[CompilerGenerated]
	private sealed class <OnAfterOpen>d__67 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18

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
		public <OnAfterOpen>d__67(int <>1__state) { }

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

	[Header("Unique")]
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x118
	[SerializeField]
	private SlotDynamicGrid slotDynamicGrid; //Field offset: 0x120
	[SerializeField]
	private CardTitlePanel cardTitlePanel; //Field offset: 0x128
	[SerializeField]
	private ArtifactsBlock artifactsBlock; //Field offset: 0x130
	[SerializeField]
	private SellPanel sellPanel; //Field offset: 0x138
	[SerializeField]
	private DownloadImage cardIcon; //Field offset: 0x140
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x148
	[SerializeField]
	[Space]
	private ArtifactInfo leftInfo; //Field offset: 0x150
	[SerializeField]
	private ArtifactInfo rightInfo; //Field offset: 0x158
	[SerializeField]
	private GameObject artifactsBlockState; //Field offset: 0x160
	[SerializeField]
	private GameObject sellState; //Field offset: 0x168
	[SerializeField]
	private GameObject leftInfoState; //Field offset: 0x170
	[SerializeField]
	private GameObject rightInfoState; //Field offset: 0x178
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x180
	[SerializeField]
	private GameObject setsNotificationState; //Field offset: 0x188
	[SerializeField]
	private GameObject accessoriesNotificationState; //Field offset: 0x190
	[SerializeField]
	private GameObject accessoriesNormalState; //Field offset: 0x198
	[SerializeField]
	private GameObject accessoriesDisabledState; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x1A8
	[SerializeField]
	private TMP_Text storageTitleText; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x1B8
	[SerializeField]
	private TMP_Text emptyText; //Field offset: 0x1C0
	[SerializeField]
	private TMP_Text accessoriesDisabledText; //Field offset: 0x1C8
	[SerializeField]
	private GameObject emptySlotState; //Field offset: 0x1D0
	[SerializeField]
	private SetItemSlot emptySlot; //Field offset: 0x1D8
	[SerializeField]
	private RectTransform setsRoot; //Field offset: 0x1E0
	[SerializeField]
	private RectTransform accessoriesTabTransform; //Field offset: 0x1E8
	[SerializeField]
	[Space]
	private GameObject topArrowState; //Field offset: 0x1F0
	[SerializeField]
	private GameObject bottomArrowState; //Field offset: 0x1F8
	[SerializeField]
	[Space]
	private SwapStateButton sellButton; //Field offset: 0x200
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x208
	[SerializeField]
	private FilterArtifactPopUp filterArtifactPopUp; //Field offset: 0x210
	[SerializeField]
	[Space]
	private string countFormatString; //Field offset: 0x218
	[SerializeField]
	private int setsTabIndex; //Field offset: 0x220
	[SerializeField]
	private int accessoriesTabIndex; //Field offset: 0x224
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x228
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x230
	private IFeatureRank _featureRank; //Field offset: 0x238
	private IDeckCard _deckCard; //Field offset: 0x240
	private IDataModelEquipment _selectLeftEquipment; //Field offset: 0x248
	private IDataModelEquipment _selectRightEquipment; //Field offset: 0x250
	private bool _isInitSelectLeftEquipment; //Field offset: 0x258
	private bool _isInitSelectRightEquipment; //Field offset: 0x259
	private readonly List<SetTitle> _setTitles; //Field offset: 0x260
	private readonly List<SetContent> _setContents; //Field offset: 0x268
	private readonly List<IDataModelEquipment> _equipments; //Field offset: 0x270
	private readonly Dictionary<String, Boolean> _openStates; //Field offset: 0x278
	private bool _isOpenAllInit; //Field offset: 0x280
	private bool _isOpenAll; //Field offset: 0x281
	private FilterSetsSlot _filterSetsSlot; //Field offset: 0x284
	private FilterAccessoriesSlot _filterAccessoriesSlot; //Field offset: 0x288
	private FilterArtifactType _filterArtifactType; //Field offset: 0x28C
	private FractionType _filterFraction; //Field offset: 0x290
	private int _filterRank; //Field offset: 0x294
	private EquipmentSlot _softFilterSlot; //Field offset: 0x298
	private bool _isSellMode; //Field offset: 0x29C
	private IRankLock _lockAccessoriesRank; //Field offset: 0x2A0
	private bool _isDirtyRefreshInfo; //Field offset: 0x2A8
	private bool _isDirtyUpdateSets; //Field offset: 0x2A9
	private bool _isDirtyUpdateSetsFullRefresh; //Field offset: 0x2AA
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Comparer<IDataModelEquipment> _equipmentComparer; //Field offset: 0x2B0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ArtifactsWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnEquipUnEquipEquipmentChanged>b__98_0(IDataModelEquipment e) { }

	private SetTitle AddSet(IReadOnlyCollection<IDataModelEquipment> equipments, IConfigSetEquipment set, bool isFullRefresh) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private bool CheckEquipment(IDataModelEquipment equipment, IConfigSetEquipment set) { }

	private void ClearCheckItems() { }

	private void ClearSets(bool isFullRefresh) { }

	private void CreateAccessories(bool isFullRefresh) { }

	private void CreateSets(bool isFullRefresh) { }

	private SetItemSlot FindItemSlot(IDataModelEquipment equipment) { }

	private SlotDynamicElement FindSlotElement(IDataModelEquipment equipment) { }

	public virtual WindowType get_WindowType() { }

	private void LateUpdate() { }

	public void OnAccessoriesDisabledTap() { }

	[IteratorStateMachine(typeof(<OnAfterOpen>d__67))]
	private IEnumerator OnAfterOpen() { }

	private void OnCancelSell(SellPanel sellPanel) { }

	private void OnCardDestroyed(string id) { }

	private void OnCloseInfo(ArtifactInfo artifactInfo) { }

	public virtual void OnCreate() { }

	private void OnDeselectAll(SellPanel sellPanel) { }

	private void OnEmptySlotTap(ItemSlot slot, bool isPressed) { }

	private void OnEquipUnEquipEquipmentChanged(IReadOnlyList<IDataModelEquipment> equip, IReadOnlyList<IDataModelEquipment> unEquip, string cardId, bool isDestroy, EquipUnEquipEquipmentEventSource source) { }

	private void OnFilterChanged() { }

	private void OnFilterPopUpClose() { }

	public void OnFilterTap() { }

	private void OnItemTap(ItemSlot slot) { }

	private void OnRemovedNewBadgeChanged(IDataModelEquipment dataEquipment) { }

	private void OnSelectAll(SellPanel sellPanel) { }

	private void OnSell(SellPanel sellPanel) { }

	private void OnSellEquipments() { }

	public void OnSellTap() { }

	public void OnSetIsAllOpen(bool isOpen) { }

	private void OnSetItemTap(SetItemSlot slot) { }

	private void OnSetTitleOpenChanged(SetTitle setTitle) { }

	private void OnTabSelectedTab(TabInfo tabInfo) { }

	public void OnTotalStatInfoShow() { }

	public virtual void OnVisible() { }

	private void Refresh() { }

	private void RefreshElementsState() { }

	private void RefreshInfo() { }

	private void ResetSoftFilter() { }

	protected virtual void ResetWindow() { }

	private void ScrollTo(SlotDynamicElement element) { }

	private void SelectEquipment(IDataModelEquipment equipment) { }

	private void SelectLeftEquipment(IDataModelEquipment dataEquipment) { }

	private void SelectRightEquipment(IDataModelEquipment dataEquipment) { }

	private void SetSellMode(bool isSellMode) { }

	public void Setup(IDeckCard deckCard, ItemSlot itemSlot) { }

	private void SetupFilterButton(bool isReset = false) { }

	private void TryRefreshInfo() { }

	private void TryUpdateSets(bool isFullRefresh) { }

	private void UpdateArrows() { }

	private void UpdateCount(int forceCount = -1) { }

	private void UpdateEmptyState() { }

	private void UpdateFiltredEquipmentCount() { }

	private void UpdateNotifications() { }

	private void UpdateSets(bool isFullRefresh) { }

}

