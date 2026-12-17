namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardLevelUp : BaseFeatureCardUpgrade, IFeatureCardLevelUp, IFeature
{
	[CompilerGenerated]
	private struct <CardLevelUp>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<ICardBase> sacrifices; //Field offset: 0x18
		[Nullable(0)]
		public IDeckCard targetCard; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CardLevelUpRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static List<ResourceType> sacrificeResourceTypes; //Field offset: 0x0
	[CompilerGenerated]
	private Action<IDataEventCardLevelUp> OnCardLevelUp; //Field offset: 0x20
	private DataFeatureCardLevelUp _dataFeatureCardLevelUp; //Field offset: 0x28

	public override event Action<IDataEventCardLevelUp> OnCardLevelUp
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static FeatureCardLevelUp() { }

	public FeatureCardLevelUp() { }

	[CompilerGenerated]
	public override void add_OnCardLevelUp(Action<IDataEventCardLevelUp> value) { }

	[AsyncStateMachine(typeof(<CardLevelUp>d__8))]
	public override UniTask CardLevelUp(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices) { }

	public override bool CheckLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards) { }

	public override List<ICardBase> GetAllSacrificeCards(IDeckCard card) { }

	public override ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card) { }

	public override ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp) { }

	public override int GetCardTotalExp(IDeckCard card) { }

	public IExpCard GetExpCard(ResourceType resource, int amount) { }

	public override int GetExpForLevel(int level, IDeckCard card) { }

	public override int GetExpForLevel(int level, int rank) { }

	public override int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard) { }

	public int GetExpFromSacrificeResource(IDeckCard upgradeCard, ResourceType resource) { }

	public override int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards) { }

	public ResourceType GetLevelUpPriceResourceType() { }

	private void InvokeOnCardLevelUp(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnCardLevelUp(Action<IDataEventCardLevelUp> value) { }

}

