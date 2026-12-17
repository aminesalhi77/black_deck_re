namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardEvolve : BaseFeatureCardUpgrade, IFeatureCardEvolve, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ResourceType resType; //Field offset: 0x10
		public RarityType rarity; //Field offset: 0x14
		[Nullable(0)]
		public FeatureCardEvolve <>4__this; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal ICardBase <GetAllSacrificeCards>b__0() { }

	}

	[CompilerGenerated]
	private struct <CardEvolve>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardEvolve <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<ICardBase> sacrifices; //Field offset: 0x20
		[Nullable(0)]
		public IDeckCard targetCard; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CardEvolveRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly List<ResourceType> SacrificeResourceTypes; //Field offset: 0x0
	public static readonly Dictionary<ResourceType, RarityType> SacrificeResourceTypesRarity; //Field offset: 0x8
	[CompilerGenerated]
	private Action<IDataEventCardEvolve> OnCardEvolve; //Field offset: 0x20
	private DataFeatureCardEvolve _dataFeatureCardEvolve; //Field offset: 0x28

	public override event Action<IDataEventCardEvolve> OnCardEvolve
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static FeatureCardEvolve() { }

	public FeatureCardEvolve() { }

	[CompilerGenerated]
	public override void add_OnCardEvolve(Action<IDataEventCardEvolve> value) { }

	[AsyncStateMachine(typeof(<CardEvolve>d__9))]
	public override UniTask CardEvolve(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices) { }

	public override bool CheckEvolvePrice(IDeckCard card) { }

	public override List<ICardBase> GetAllSacrificeCards(IDeckCard card) { }

	public IEvolveCard GetEvolveCard(ResourceType resourceType, int rarity, int amount) { }

	public override int GetEvolvePrice(IDeckCard card) { }

	public ResourceType GetEvolvePriceResourceType() { }

	public static RarityType GetEvolveSacrificeResourceRarity(ResourceType resType) { }

	public override int GetSacrificeCountForEvolve(IDeckCard card) { }

	private void InvokeOnCardEvolve(IEventBase eventBase) { }

	public override bool IsCardReadyToEvolve(IDeckCard card) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnCardEvolve(Action<IDataEventCardEvolve> value) { }

}

