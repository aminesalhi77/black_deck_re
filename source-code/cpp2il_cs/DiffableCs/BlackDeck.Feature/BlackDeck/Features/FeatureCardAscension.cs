namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardAscension : BaseFeatureCardUpgrade, IFeatureCardAscension, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		[NullableContext(0)]
		internal bool <GetAscensionPrice>b__0(IAscensionPrice p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public ResourceType targetSoul; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <GetSoulMixPrice>b__0(ISoulCraftPrice p) { }

	}

	[CompilerGenerated]
	private struct <CardAscension>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard targetCard; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CardAscensionRequest> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static List<ResourceType> ascensionResourceTypes; //Field offset: 0x0
	[CompilerGenerated]
	private Action<IDataEventCardAscension> OnCardAscension; //Field offset: 0x20
	[CompilerGenerated]
	private Action<ResourceType, Int32> OnMixSouls; //Field offset: 0x28
	private DataFeatureCardCollection _dataFeatureCardCollection; //Field offset: 0x30

	public override event Action<IDataEventCardAscension> OnCardAscension
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<ResourceType, Int32> OnMixSouls
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static FeatureCardAscension() { }

	public FeatureCardAscension() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private IExpCard <GetAllAscensionResourceTypes>b__15_0(ResourceType resType) { }

	[CompilerGenerated]
	public override void add_OnCardAscension(Action<IDataEventCardAscension> value) { }

	[CompilerGenerated]
	public override void add_OnMixSouls(Action<ResourceType, Int32> value) { }

	[AsyncStateMachine(typeof(<CardAscension>d__12))]
	public override UniTask CardAscension(IDeckCard targetCard) { }

	public override bool CheckAscensionPrice(IDeckCard card) { }

	public bool CheckSoulMixPrice(ResourceType targetSoul, int amount) { }

	public override bool CheckSoulMixResources(ResourceType targetSoul, int amount) { }

	public override IReadOnlyList<IResourceItem> GetAllAscensionResourceTypes() { }

	public override IReadOnlyList<IResourcePrice> GetAscensionPrice(IDeckCard card) { }

	public override int GetSoulMixPrice(ResourceType targetSoul, int amount) { }

	private ResourceType GetSoulMixPriceResourceType() { }

	private int GetSoulMixSacrificeCount(int amount = 1) { }

	private void InvokeOnCardAscension(IEventBase eventBase) { }

	private void InvokeOnMixSouls(IEventBase eventBase) { }

	public override UniTask MixSouls(ResourceType targetSoul, int amount) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnCardAscension(Action<IDataEventCardAscension> value) { }

	[CompilerGenerated]
	public override void remove_OnMixSouls(Action<ResourceType, Int32> value) { }

	public override bool TryGetSoulNextTier(ResourceType soul, out ResourceType outValue) { }

	public override bool TryGetSoulPrevTier(ResourceType soul, out ResourceType outValue) { }

}

