namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogicsTrigger : IBattleLogicsTrigger
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IAbilitiesWeightTags, Boolean> <>9__21_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IAbilitiesWeightTags, Int32> <>9__21_1; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCard> <>9__28_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCard> <>9__28_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCard> <>9__28_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCard> <>9__28_3; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <ExecuteChainDamage>b__28_0(IBattleCard item) { }

		internal bool <ExecuteChainDamage>b__28_1(IBattleCard item) { }

		internal bool <ExecuteChainDamage>b__28_2(IBattleCard item) { }

		internal bool <ExecuteChainDamage>b__28_3(IBattleCard item) { }

		[NullableContext(0)]
		internal bool <ExecuteTriggerOnTrigger>b__21_0(IAbilitiesWeightTags tt) { }

		[NullableContext(0)]
		internal int <ExecuteTriggerOnTrigger>b__21_1(IAbilitiesWeightTags tt) { }

	}

	[CompilerGenerated]
	private struct <ExecuteTriggerOnCardParry>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogicsTrigger <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCard targetCard; //Field offset: 0x20
		[Nullable(0)]
		public IBattleCardEffect effect; //Field offset: 0x28
		public BigNumber triggerValue; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly BattleLogics _controller; //Field offset: 0x10
	private BigNumber _chainDamagePower; //Field offset: 0x18
	private IBattleCard _chainDamageAttackCard; //Field offset: 0x28
	private Nullable<BattleTeamType> _chainDamageTargetTeamType; //Field offset: 0x30

	public BattleLogicsTrigger(BattleLogics controller) { }

	[CompilerGenerated]
	private bool <ExecuteTriggerOnCardParry>b__15_0() { }

	[CompilerGenerated]
	private bool <ExecuteTriggerOnCardParry>b__15_1() { }

	private void CheckAbilityUsage(IBattleCardAbilityBase ability, bool wasUsed) { }

	public override void ExecuteChainDamage(IBattleCard attackCard, IBattleCard targetCard, bool isFirst, IBattleCardEffect previousEffect) { }

	public override void ExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public override void ExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public override void ExecuteTriggerOnCardDamage(IBattleCard targetCard, IBattleCardEffect effect, BigNumber overFlowValue) { }

	public override void ExecuteTriggerOnCardDeath(IBattleCard targetCard, IReadOnlyList<IBattleCardEffect> effects, bool exile, ref bool deadTriggerExecuted) { }

	[AsyncStateMachine(typeof(<ExecuteTriggerOnCardParry>d__15))]
	public override UniTask ExecuteTriggerOnCardParry(IBattleCard targetCard, IBattleCardEffect effect, BigNumber triggerValue) { }

	public override void ExecuteTriggerOnCreate(IBattleCard targetCard) { }

	public override void ExecuteTriggerOnDistribute(IBattleCardAbilityBase ability) { }

	public override void ExecuteTriggerOnPhaseIn(IBattleCard targetCard) { }

	public override void ExecuteTriggerOnReincarnate(IBattleCard targetCard) { }

	public override void ExecuteTriggerOnShieldBreak(IBattleCard targetCard, bool isPenetrated) { }

	public override void ExecuteTriggerOnSpawn(IBattleCard targetCard) { }

	public override void ExecuteTriggerOnStartBattle() { }

	public override void ExecuteTriggerOnStatic(IBattleCard targetCard = null) { }

	public override void ExecuteTriggerOnTransformation(IBattleCard targetCard) { }

	public override void ExecuteTriggerOnTrigger(IBattleCardEffect effect) { }

	public override void ExecuteUpdateCardsState(IBattleCard removeCard) { }

	private IReadOnlyList<IBattleCardEffect> GenerateEffects(IReadOnlyList<IBattleCardAbilityBase> abilities, List<IBattleCard> cardsValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public override List<IBattleCardEffect> PreExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public override List<IBattleCardEffect> PreExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	private void TryExecuteImmediatelyAbilities(IReadOnlyList<IBattleCardAbilityBase> abilities, List<IBattleCard> cardsValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	private void TryExecuteImmediatelyEffects(ref List<IBattleCardEffect>& effects) { }

	private void TryForceApplyDistributeAbility(AbilityTriggerType triggerType, ref List<IBattleCardEffect>& effects) { }

}

