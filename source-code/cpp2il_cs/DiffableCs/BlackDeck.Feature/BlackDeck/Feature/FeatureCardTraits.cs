namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardTraits : BaseFeatureCardUpgrade, IFeatureCardTraits, IFeature, IFeatureUpdate
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public ResourceType resType; //Field offset: 0x10
		public RarityType rarity; //Field offset: 0x14
		[Nullable(0)]
		public FeatureCardTraits <>4__this; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal ICardBase <GetAllSacrificeCards>b__0() { }

	}

	[CompilerGenerated]
	private struct <TraitLevelUp>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<ICardBase> sacrifices; //Field offset: 0x18
		[Nullable(0)]
		public IDeckCard upgradeCard; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestTraitLevelUp> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<IDataEventCardTraitify> OnCardTraitify; //Field offset: 0x20
	private DataFeatureCardEvolve _dataFeatureCardEvolve; //Field offset: 0x28
	private DataFeatureCardTraits _dataFeatureCardTraits; //Field offset: 0x30

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event Action<IDataEventCardTraitify> OnCardTraitify
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureCardTraits() { }

	[CompilerGenerated]
	public override void add_OnCardTraitify(Action<IDataEventCardTraitify> value) { }

	public override bool CheckTraitLevelUp(IDeckCard card, int sacrificeCount) { }

	public override List<ICardBase> GetAllSacrificeCards(IDeckCard card) { }

	public override int GetSacrificeCardRankForTraitify(IDeckCard card) { }

	public override int GetSacrificeCountForTraitify(IDeckCard card) { }

	private void InvokeOnCardTraitify(IEventBase eventBase) { }

	public override bool IsCanTraits(IDeckCard card) { }

	public override bool IsEnoughResourcesToTrait(IDeckCard card) { }

	public override bool IsSupportTraits(IConfigCard card) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	public override void OnUpdate(float deltaTime) { }

	public override int PriceCoinTraitLevelUp(IDeckCard card) { }

	public override int PriceStarDustTraitLevelUp(IDeckCard card) { }

	[CompilerGenerated]
	public override void remove_OnCardTraitify(Action<IDataEventCardTraitify> value) { }

	[AsyncStateMachine(typeof(<TraitLevelUp>d__11))]
	public override UniTask TraitLevelUp(IDeckCard upgradeCard, IReadOnlyList<ICardBase> sacrifices, CancellationToken token) { }

}

