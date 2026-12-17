namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogicsDelivery : IBattleLogicsDelivery
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__10_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__10_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__11_1; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__15_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__18_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <CombineEffects>b__18_0(IBattleCardEffect item) { }

		[NullableContext(0)]
		internal bool <DeliveryEffectFinish>b__11_1(IBattleCardEffect effect) { }

		internal bool <DeliveryEffectProcessing>b__10_0(IBattleCardEffect item) { }

		internal bool <DeliveryEffectProcessing>b__10_1(IBattleCardEffect item) { }

		internal bool <StartMove>b__15_1(IBattleCardEffect item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public BattleLogicsDelivery <>4__this; //Field offset: 0x10
		public int waitCounter; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> cardEffects; //Field offset: 0x20

		public <>c__DisplayClass10_0() { }

		internal void <DeliveryEffectProcessing>g__Action|2(int count) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_1
	{
		public int effectsCount; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass10_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass10_1() { }

		internal void <DeliveryEffectProcessing>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public BattleLogicsDelivery <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> effects; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCard targetCard; //Field offset: 0x20
		[Nullable(0)]
		public IBattleCard ownerCard; //Field offset: 0x28
		public bool isRetaliate; //Field offset: 0x30
		public CardParticleEffectsType particle; //Field offset: 0x34
		[Nullable(0)]
		public Action afterDelivery; //Field offset: 0x38

		public <>c__DisplayClass11_0() { }

		internal void <DeliveryEffectFinish>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public BattleLogicsDelivery <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCard attackCard; //Field offset: 0x18
		public bool animationComplete; //Field offset: 0x20
		[Nullable(0)]
		public IBattleCard targetCard; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> effect1; //Field offset: 0x30
		public bool isNeedRetaliate; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> effect2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> effects; //Field offset: 0x48

		public <>c__DisplayClass15_0() { }

		internal BigNumber <StartMove>b__0(BigNumber x, IBattleCard card) { }

		internal bool <StartMove>b__10() { }

		internal void <StartMove>b__2() { }

		internal bool <StartMove>b__4() { }

		internal bool <StartMove>b__5() { }

		internal void <StartMove>b__6() { }

		internal bool <StartMove>b__7() { }

		internal bool <StartMove>b__8() { }

		internal bool <StartMove>b__9() { }

		internal void <StartMove>g__Action1|3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public List<ValueTuple`2<Int32, IBattleCardEffect>> found; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <RemoveBadStatusEffect>b__0(IBattleCardEffect e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_1
	{
		[Nullable(0)]
		public IBattleCardEffect e; //Field offset: 0x10

		public <>c__DisplayClass19_1() { }

		[NullableContext(0)]
		internal bool <RemoveBadStatusEffect>b__1(ValueTuple<Int32, IBattleCardEffect> f) { }

	}

	[CompilerGenerated]
	private struct <DeliveryEffectStart>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> effects; //Field offset: 0x18
		[Nullable(0)]
		public BattleLogicsDelivery <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<String> <deliveryKeys>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartMove>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogicsDelivery <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IBattleCard attackCard; //Field offset: 0x28
		[Nullable(0)]
		public IBattleCard targetCard; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass15_0 <>8__1; //Field offset: 0x38
		[Nullable(0)]
		private string <deliveryKey>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IBattleCard> <targetCards>5__3; //Field offset: 0x48
		private BigNumber <damageToTargets>5__4; //Field offset: 0x50
		private BigNumber <damageToAttacker>5__5; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x70
		private Awaiter <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly BattleLogics _controller; //Field offset: 0x10
	private bool _deliveryEffectInProgress; //Field offset: 0x18
	private int _deliveryEffectProcessingCount; //Field offset: 0x1C
	private readonly List<List`1<IBattleCardEffect>> _cardEffectsOrder; //Field offset: 0x20

	public bool IsDeliveryEffectInProgress
	{
		 get { } //Length: 8
	}

	public BattleLogicsDelivery(BattleLogics controller) { }

	[CompilerGenerated]
	private bool <DeliveryEffectStart>b__8_0() { }

	[CompilerGenerated]
	private bool <DeliveryEffectStart>b__8_1() { }

	[CompilerGenerated]
	private bool <DeliveryEffectStart>b__8_2() { }

	public override void AddEffect(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, bool isRetaliate = false) { }

	private List<IBattleCardEffect> CombineEffects(ref List<IBattleCardEffect>& effects) { }

	public override void DeliveryChainDamageEffect(List<IBattleCardEffect> effects, IBattleCard fxStartPosCard = null) { }

	private void DeliveryEffectFinish(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, Action afterDelivery, bool needDelivery, IBattleCard fxStartPosCard = null, bool isRetaliate = false) { }

	private void DeliveryEffectFinish(IBattleCardEffect effect) { }

	private void DeliveryEffectProcessing(List<IBattleCardEffect> cardEffects, bool needDelivery, IBattleCard fxStartPosCard = null, bool isRetaliate = false) { }

	[AsyncStateMachine(typeof(<DeliveryEffectStart>d__8))]
	public override UniTask DeliveryEffectStart(List<IBattleCardEffect> effects) { }

	private void EffectFinish(IBattleCardEffect effect) { }

	public bool get_IsDeliveryEffectInProgress() { }

	private static void GetEffectByType(IEnumerable<IBattleCardEffect> effects, out ParticleArrowType arrow, out CardParticleEffectsType particle, bool isAttack) { }

	private static void GetEffectByType(IBattleCardEffect effect, ref ParticleArrowType arrow, ref CardParticleEffectsType particle, bool isAttack) { }

	private IBattleCardEffect GetTrampleEffect(IBattleCard attackCard, IBattleCard targetCard, IReadOnlyList<IBattleCard> targetCards) { }

	private bool IsRemoveEffect(IBattleCardEffect effect) { }

	private int RemoveBadStatusEffect(ref List<IBattleCardEffect>& effects) { }

	public override void Reset() { }

	[AsyncStateMachine(typeof(<StartMove>d__15))]
	public override UniTask<Boolean> StartMove(IBattleCard attackCard, IBattleCard targetCard) { }

}

