namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureMarket : FeatureBase, IFeatureMarket, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal void <RefreshLoot>b__0(RefreshMarketLootRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <PurchaseSlot>b__0(PurchaseMarketSlotRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal void <PurchaseReward>b__0(PurchaseMarketItemRequest r) { }

	}

	[CompilerGenerated]
	private struct <PurchaseReward>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18
		public int id; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseMarketItemRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<Int32> OnSlotPurchase; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnLootRefresh; //Field offset: 0x18

	public override event Action OnLootRefresh
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<Int32> OnSlotPurchase
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override int GetRefreshPrice
	{
		 get { } //Length: 292
	}

	public override TimeSpan GetRefreshTime
	{
		 get { } //Length: 712
	}

	public override bool IsCanBuyRefresh
	{
		 get { } //Length: 436
	}

	public override int SlotsCount
	{
		 get { } //Length: 412
	}

	public FeatureMarket() { }

	[CompilerGenerated]
	public override void add_OnLootRefresh(Action value) { }

	[CompilerGenerated]
	public override void add_OnSlotPurchase(Action<Int32> value) { }

	public override int get_GetRefreshPrice() { }

	public override TimeSpan get_GetRefreshTime() { }

	public override bool get_IsCanBuyRefresh() { }

	public override int get_SlotsCount() { }

	public override int GetFirstLockSlotId() { }

	public override int GetPriceItem(int id) { }

	public override IDataModelItem GetSlotItem(int id) { }

	public override IConfigMarketSlot GetUnlockSlotPrice() { }

	public override bool IsCanBuyItem(int id) { }

	public override bool IsCanBuySlot(int id) { }

	public override bool IsCanUnlock(int id) { }

	public override bool IsHaseResourceToBuy(int id) { }

	public override bool IsLock(int id) { }

	public override bool IsPurchased(int id) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnLootRefreshed() { }

	public override void OnOpen() { }

	private void OnSlotPurchased(IEventBase eventBase) { }

	[AsyncStateMachine(typeof(<PurchaseReward>d__15))]
	public override UniTask PurchaseReward(int id, Action onComplete = null) { }

	public override void PurchaseSlot(Action onComplete = null) { }

	public override void RefreshLoot(Action onComplete = null) { }

	[CompilerGenerated]
	public override void remove_OnLootRefresh(Action value) { }

	[CompilerGenerated]
	public override void remove_OnSlotPurchase(Action<Int32> value) { }

}

