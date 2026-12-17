namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardAbilityUpgrade : BaseFeatureCardUpgrade, IFeatureCardAbilityUpgrade, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public ResourceType resType; //Field offset: 0x10
		public RarityType rarity; //Field offset: 0x14
		[Nullable(0)]
		public FeatureCardAbilityUpgrade <>4__this; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal ICardBase <GetAllSacrificeCards>b__0() { }

	}

	[CompilerGenerated]
	private struct <CardAbilityUpgrade>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardAbilityUpgrade <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<ICardBase> sacrifices; //Field offset: 0x20
		[Nullable(0)]
		public IDeckCard targetCard; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CardAbilityUpgradeRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly List<ResourceType> SacrificeResourceTypes; //Field offset: 0x0
	private static readonly Dictionary<ResourceType, RarityType> SacrificeResourceTypesRarity; //Field offset: 0x8
	[CompilerGenerated]
	private Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded; //Field offset: 0x20
	private IFeatureDecks _featureDecks; //Field offset: 0x28
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x30
	private DataFeatureCardAbilityUpgrade _dataFeatureCardAbilityUpgrade; //Field offset: 0x38

	public override event Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static FeatureCardAbilityUpgrade() { }

	public FeatureCardAbilityUpgrade() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <IsNotification>b__13_0(ICardBase c) { }

	[CompilerGenerated]
	public override void add_OnCardAbilityUpgraded(Action<IDataEventCardAbilityUpgraded> value) { }

	[AsyncStateMachine(typeof(<CardAbilityUpgrade>d__11))]
	public override UniTask CardAbilityUpgrade(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices) { }

	public override bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount) { }

	public List<Int32> GetAbilityUpgradableSlots(IDeckCard card) { }

	public override int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount) { }

	public ResourceType GetAbilityUpgradePriceResourceType() { }

	public override List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard) { }

	public override int GetCardAbilityUpgradeCountAvailable(IDeckCard card) { }

	public override int GetCardAbilityUpgradeCountAvailableForSlot(AbilitySlot slot, IDeckCard card) { }

	private RarityType GetSacrificeResourceRarity(ResourceType resType) { }

	private void InvokeOnCardAbilityUpgraded(IEventBase eventBase) { }

	public override bool IsNotification(IDeckCard deckCard) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnCardAbilityUpgraded(Action<IDataEventCardAbilityUpgraded> value) { }

}

