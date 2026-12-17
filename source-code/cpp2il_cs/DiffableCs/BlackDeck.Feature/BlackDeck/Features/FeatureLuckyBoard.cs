namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureLuckyBoard : FeatureBase, IFeatureLuckyBoard, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<IGameItemWeight> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <TryShowLuckyBord>b__20_0(IGameItemWeight x, IGameItemWeight y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public FeatureLuckyBoard <>4__this; //Field offset: 0x10
		public int rewardId; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <ApplyLoot>b__0(IGameItemWeight x) { }

	}

	[CompilerGenerated]
	private struct <ApplyLoot>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<DataRequestLuckyBoardSpinResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLuckyBoard <>4__this; //Field offset: 0x20
		public int rewardId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass22_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestLuckyBoardSpin> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Spin>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLuckyBoard <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryShowLuckyBord>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLuckyBoard <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private class LuckyBoardItemView : IGameItemWeight
	{
		[CompilerGenerated]
		private float <Weight>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IDataLootConfig <Item>k__BackingField; //Field offset: 0x18

		public override IDataLootConfig Item
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public private override float Weight
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public LuckyBoardItemView(IGameItemWeight data) { }

		[CompilerGenerated]
		public override IDataLootConfig get_Item() { }

		[CompilerGenerated]
		public override float get_Weight() { }

		[CompilerGenerated]
		private void set_Weight(float value) { }

		public override void SetWeight(float newWeight) { }

	}

	private const int SLOTS_COUNT = 9; //Field offset: 0x0
	private readonly List<IGameItemWeight> _items; //Field offset: 0x10
	private readonly List<IGameItemWeight> _itemsView; //Field offset: 0x18
	private ILootPackage _lootPackage; //Field offset: 0x20
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x28
	private int _spinCounter; //Field offset: 0x30
	private string _luckyBoardGuid; //Field offset: 0x38
	[CompilerGenerated]
	private int <BestRewardId>k__BackingField; //Field offset: 0x40

	public private override int BestRewardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool IsFreeSpin
	{
		 get { } //Length: 196
	}

	public override IReadOnlyList<IGameItemWeight> Items
	{
		 get { } //Length: 8
	}

	public FeatureLuckyBoard() { }

	[AsyncStateMachine(typeof(<ApplyLoot>d__22))]
	public override UniTask<DataRequestLuckyBoardSpinResult> ApplyLoot(int rewardId, CancellationToken token) { }

	[CompilerGenerated]
	public override int get_BestRewardId() { }

	public override bool get_IsFreeSpin() { }

	public override IReadOnlyList<IGameItemWeight> get_Items() { }

	private int GetRandomReward(IReadOnlyList<IGameItemWeight> items) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void RemoveRewardAt(int index) { }

	[CompilerGenerated]
	private void set_BestRewardId(int value) { }

	[AsyncStateMachine(typeof(<Spin>d__21))]
	[NullableContext(0)]
	public override UniTask<Int32> Spin(RectTransform rectTransform, CancellationToken token) { }

	public override void Triggered(string packId) { }

	private void TriggeredHandler(IEventBase eventBase) { }

	[AsyncStateMachine(typeof(<TryShowLuckyBord>d__20))]
	public override UniTask TryShowLuckyBord(CancellationToken token) { }

	private void UpdateRewards() { }

}

