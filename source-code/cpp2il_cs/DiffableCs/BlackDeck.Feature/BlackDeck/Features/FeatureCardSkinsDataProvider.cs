namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureCardSkinsDataProvider : IFeatureCardSkinsDataProvider
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public string skinId; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <GetCardSkinState>b__0(IDataModelCardSkin s) { }

	}

	[CompilerGenerated]
	private struct <AltUpgradeCardSkin>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x20
		[Nullable(0)]
		public string skinId; //Field offset: 0x28
		[Nullable(0)]
		public IReadOnlyDictionary<ResourceType, Int32> price; //Field offset: 0x30
		[Nullable(0)]
		public FeatureCardSkinsDataProvider <>4__this; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private DataRequestUpgradeCardSkin <request>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestUpgradeCardSkin> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AssignCardSkin>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x18
		[Nullable(0)]
		public string skinId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureCardSkinsDataProvider <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAssignCardSkin> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResetCardSkin>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x18
		[Nullable(0)]
		public string skinId; //Field offset: 0x20
		public int price; //Field offset: 0x28
		public ResourceType priceResource; //Field offset: 0x2C
		[Nullable(0)]
		public IReadOnlyDictionary<ResourceType, Int32> returnResources; //Field offset: 0x30
		[Nullable(0)]
		public FeatureCardSkinsDataProvider <>4__this; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestResetCardSkin> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SelectCardSkin>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x18
		[Nullable(0)]
		public string skinId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureCardSkinsDataProvider <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestSelectCardSkin> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SelectDefaultCardSkin>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x18
		[Nullable(0)]
		public FeatureCardSkinsDataProvider <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestSelectCardSkin> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpgradeCardSkin>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ResourceType resourceType; //Field offset: 0x20
		public int price; //Field offset: 0x24
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x28
		[Nullable(0)]
		public string skinId; //Field offset: 0x30
		[Nullable(0)]
		public FeatureCardSkinsDataProvider <>4__this; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private DataRequestUpgradeCardSkin <request>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestUpgradeCardSkin> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IData _data; //Field offset: 0x10
	private readonly IFeatureCardSkinsConfigProvider _configProvider; //Field offset: 0x18

	public FeatureCardSkinsDataProvider(IData data, IFeatureCardSkinsConfigProvider configProvider) { }

	[AsyncStateMachine(typeof(<AltUpgradeCardSkin>d__14))]
	public override UniTask<Boolean> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, IReadOnlyDictionary<ResourceType, Int32> price, CancellationToken token) { }

	[AsyncStateMachine(typeof(<AssignCardSkin>d__10))]
	public override UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public override int GetAvailableSkinsCount(string skinId) { }

	public override IReadOnlyList<IDataModelCardSkin> GetCardAttachedSkins(string cardId) { }

	public override CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId) { }

	public override int GetCurrentSkinLevel(IDeckCard deckCard, string skinId) { }

	public override int GetResourceCount(ResourceType resourceType) { }

	public override string GetSelectedCardSkinId(IDeckCard deckCard) { }

	public override bool HasResource(int price, ResourceType resourceType) { }

	[AsyncStateMachine(typeof(<ResetCardSkin>d__15))]
	public override UniTask ResetCardSkin(IDeckCard deckCard, string skinId, int price, ResourceType priceResource, IReadOnlyDictionary<ResourceType, Int32> returnResources, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SelectCardSkin>d__11))]
	public override UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SelectDefaultCardSkin>d__12))]
	public override UniTask SelectDefaultCardSkin(IDeckCard deckCard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UpgradeCardSkin>d__13))]
	public override UniTask<Boolean> UpgradeCardSkin(IDeckCard deckCard, string skinId, int price, ResourceType resourceType, CancellationToken token) { }

}

