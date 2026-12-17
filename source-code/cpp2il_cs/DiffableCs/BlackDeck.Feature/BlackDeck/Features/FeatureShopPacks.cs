namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureShopPacks : FeatureBase, IFeatureShopPacks, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public FeatureShopPacks <>4__this; //Field offset: 0x10
		public ShopTabs tabs; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <TabChanged>b__0(DisableShopAlertsRequest x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal void <OnPurchaseButtonClick>b__0(PurchaseShopRewardRequest _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal void <OnPurchaseButtonClick>b__0(PurchaseShopRewardRequest x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public IConfigCardSkin cardSkin; //Field offset: 0x10
		[Nullable(0)]
		public FeatureShopPacks <>4__this; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <IsContainsCardSkinItem>b__0(IConfigShopPack p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <IsCanShow>b__0(IDataModelShopPack shopPack) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		[NullableContext(0)]
		internal bool <IsLocked>b__0(IDataModelShopPack shopPack) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <IsStock>b__0(IDataModelShopPack shopPack) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		[NullableContext(0)]
		internal bool <GetCooldownTimer>b__0(IDataModelShopPack shopPack) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		[NullableContext(0)]
		internal bool <IsHaseFree>b__0(IDataModelShopPack shopPack) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public string packId; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		[NullableContext(0)]
		internal bool <GetState>b__0(IDataModelShopPack shopPack) { }

	}

	[CompilerGenerated]
	private sealed class <MultiplyLoot>d__52 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataModelItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> loot; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelItem> <>3__loot; //Field offset: 0x30
		private int factor; //Field offset: 0x38
		public int <>3__factor; //Field offset: 0x3C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataModelItem> <>7__wrap1; //Field offset: 0x40
		[Nullable(0)]
		private IDataModelItem <dataModelItem>5__3; //Field offset: 0x48
		[Nullable(0)]
		private DataModelItem <duplicate>5__4; //Field offset: 0x50
		private int <i>5__5; //Field offset: 0x58

		private override IDataModelItem System.Collections.Generic.IEnumerator<BlackDeck.IDataModelItem>.Current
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
		public <MultiplyLoot>d__52(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IDataModelItem> System.Collections.Generic.IEnumerable<BlackDeck.IDataModelItem>.GetEnumerator() { }

		[DebuggerHidden]
		private override IDataModelItem System.Collections.Generic.IEnumerator<BlackDeck.IDataModelItem>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseButtonClick>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20
		[Nullable(0)]
		public FeatureShopPacks <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string id; //Field offset: 0x30
		public bool isAdReward; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private PurchaseShopRewardRequest <request>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseShopRewardRequest> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseButtonClick>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureShopPacks <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string id; //Field offset: 0x28
		public int amount; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private PurchaseShopRewardRequest <request>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseShopRewardRequest> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseButtonClick>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18
		[Nullable(0)]
		public FeatureShopPacks <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string id; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseShopRewardRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PurchaseIapPack>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureShopPacks <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string packId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<PurchaseResult> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<String> OnPackPurchase; //Field offset: 0x10
	[CompilerGenerated]
	private Action<ShopTabs> OnTabChanged; //Field offset: 0x18
	private IFeaturePackage _featurePackage; //Field offset: 0x20
	private IFeatureIAP _featureIAP; //Field offset: 0x28
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x30

	public override event Action<String> OnPackPurchase
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<ShopTabs> OnTabChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureShopPacks() { }

	[CompilerGenerated]
	public override void add_OnPackPurchase(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnTabChanged(Action<ShopTabs> value) { }

	public override int GetAllCountAlerts() { }

	public override Color GetBackColor(string id) { }

	public override TimeSpan GetCooldownTimer(string id) { }

	public override int GetCountAlerts(ShopTabs tab) { }

	public override int GetDiscount(string id) { }

	public override IGameItemGroup GetGameItemGroup(string id) { }

	public override string GetLocalizedNameCategory(string category) { }

	public override string GetLocalizeLabel(string id) { }

	public override string GetLocalizeSubtitle(string id) { }

	private IReadOnlyList<IDataModelItem> GetLoot(IConfigShopPack packageConfig) { }

	public override IReadOnlyList<IDataModelItem> GetLoot(string id, int amount = 1) { }

	public override string GetLootText(string id) { }

	public override string GetPacksDescription(string id) { }

	public override string GetPacksImageName(string id, bool packInfo = false) { }

	public override Dictionary<ShopTabs, Dictionary`2<String, List`1<IConfigShopPack>>> GetPacksInfoTabs(string shopId = null) { }

	public override string GetPrice(string id, int count = 1) { }

	public override string GetRefreshText(string id, IDataModelShopPack modelShopPack) { }

	public override int GetResourcePrice(string id) { }

	public override ShopPackState GetState(string packId) { }

	public override string GetTagImageName(string id) { }

	public bool HasIcon(string id) { }

	public override bool HasPackageIcon(string id) { }

	public override bool HasTagImage(string id) { }

	private void InvokeOnPackPurchase(IEventBase eventBase) { }

	public override bool IsCanShow(string id) { }

	public override bool IsConfirmPurchaseWindow(string packId) { }

	public override bool IsContainsCardSkinItem(string shopId, IConfigCardSkin cardSkin) { }

	public override bool IsFull(string id) { }

	public override bool IsHaseFree(string id) { }

	public override bool IsHasFreeTab(ShopTabs tab) { }

	public override bool IsHasResourceToBuy(string id, int amount = 1) { }

	public override bool IsLocked(string id) { }

	public override bool IsNeedShowRefreshText(string id) { }

	public override bool IsShowLootText(string id) { }

	public override bool IsStock(string id) { }

	[IteratorStateMachine(typeof(<MultiplyLoot>d__52))]
	private IEnumerable<IDataModelItem> MultiplyLoot(IReadOnlyList<IDataModelItem> loot, int factor) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<OnPurchaseButtonClick>d__16))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, bool isAdReward = false) { }

	[AsyncStateMachine(typeof(<OnPurchaseButtonClick>d__17))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> OnPurchaseButtonClick(string id, int amount, CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnPurchaseButtonClick>d__18))]
	public override UniTask OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, string source) { }

	[AsyncStateMachine(typeof(<PurchaseIapPack>d__15))]
	[NullableContext(0)]
	public override UniTask<Boolean> PurchaseIapPack(string packId, CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnPackPurchase(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnTabChanged(Action<ShopTabs> value) { }

	private IReadOnlyList<IDataModelItem> SubscriptionBoostLoot(IReadOnlyList<IDataModelItem> loot) { }

	public override void TabChanged(string shopId, ShopTabs tabs) { }

}

