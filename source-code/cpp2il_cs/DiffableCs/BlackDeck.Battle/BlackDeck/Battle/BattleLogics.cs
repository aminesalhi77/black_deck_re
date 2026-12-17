namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogics : IBattleLogics
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__188_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__194_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__194_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__196_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__199_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__199_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__199_2; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__199_4; //Field offset: 0x40
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__199_5; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__204_0; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__204_3; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__204_4; //Field offset: 0x60
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__206_0; //Field offset: 0x68
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__207_0; //Field offset: 0x70
		[Nullable(0)]
		public static Func<IBattleCard, String> <>9__216_0; //Field offset: 0x78

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CheckGameIsWin>b__196_0(IBattleCard card) { }

		[NullableContext(0)]
		internal bool <CheckLeaderIsAlive>b__199_0(IBattleCard card) { }

		[NullableContext(0)]
		internal BigNumber <CheckLeaderIsAlive>b__199_1(IBattleCard card) { }

		[NullableContext(0)]
		internal bool <CheckLeaderIsAlive>b__199_2(IBattleCard cardAly) { }

		[NullableContext(0)]
		internal BigNumber <CheckLeaderIsAlive>b__199_4(IBattleCard card) { }

		[NullableContext(0)]
		internal bool <CheckLeaderIsAlive>b__199_5(IBattleCard enemyCards) { }

		[NullableContext(0)]
		internal bool <CheckSkipTurn>b__204_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <CheckSkipTurn>b__204_3(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <CheckSkipTurn>b__204_4(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <ExecuteRogueDaggers>b__194_0(IBattleCard c) { }

		[NullableContext(0)]
		internal BigNumber <ExecuteRogueDaggers>b__194_1(IBattleCard c) { }

		[NullableContext(0)]
		internal BigNumber <GetRogueDaggerTarget>b__188_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <GetSummonInProgressCards>b__206_0(IBattleCard c) { }

		[NullableContext(0)]
		internal string <GiveCardGuildBoss>b__216_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <IsVisualEffectsInProgress>b__207_0(IBattleCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass169_0
	{
		[Nullable(0)]
		public IBattleCard card; //Field offset: 0x10

		public <>c__DisplayClass169_0() { }

		internal bool <TransferTurn>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass194_0
	{
		public bool isAnimation; //Field offset: 0x10
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCard target; //Field offset: 0x20
		[Nullable(0)]
		public Func<Boolean> <>9__3; //Field offset: 0x28

		public <>c__DisplayClass194_0() { }

		internal bool <ExecuteRogueDaggers>b__3() { }

		internal void <ExecuteRogueDaggers>g__Action|2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass199_0
	{
		public BigNumber enemyCardsMinHp; //Field offset: 0x10
		public BigNumber allyCardsMinHp; //Field offset: 0x20

		public <>c__DisplayClass199_0() { }

		[NullableContext(0)]
		internal BigNumber <CheckLeaderIsAlive>b__3(BigNumber current, IBattleCard cardAly) { }

		[NullableContext(0)]
		internal BigNumber <CheckLeaderIsAlive>b__6(BigNumber current, IBattleCard enemyCards) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass205_0
	{
		[Nullable(0)]
		public IBattleCard card; //Field offset: 0x10

		public <>c__DisplayClass205_0() { }

		internal bool <GiveCards>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass218_0
	{
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x10
		public bool isAnimationInProgress; //Field offset: 0x18
		public bool isShake; //Field offset: 0x19

		public <>c__DisplayClass218_0() { }

		internal bool <ExecuteTriggerTurnGuildBoss>b__1() { }

		internal void <ExecuteTriggerTurnGuildBoss>g__FxCallbackAction|0() { }

	}

	[CompilerGenerated]
	private struct <AdResurrect>d__201 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IBattleCard card; //Field offset: 0x18
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		[Nullable(0)]
		private string <deliveryKey>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BattleBegin>d__179 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private IFeatureTutorialStage <active>5__2; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BattleBeginGiveCards>d__180 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20
		private int <addCount>5__2; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<Int32> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BattleBeginGiveCardsGuildBoss>d__213 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Int32> <>u__1; //Field offset: 0x28
		private int <addCount>5__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckLeaderIsAlive>d__199 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public BattleTeamType teamType; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Delay>d__176 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public int millisecondsDelay; //Field offset: 0x28
		public bool ignoreTimeScale; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExecuteAfterAltarActivationTrigger>d__211 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		public BattleTeamType teamType; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExecuteRogueDaggers>d__194 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass194_0 <>8__1; //Field offset: 0x20
		[Nullable(0)]
		private IEnumerator<IBattleCard> <>7__wrap1; //Field offset: 0x28
		[Nullable(0)]
		private IBattleCard <card>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IBattleCardEffect> <effects>5__4; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExecuteTriggerTurnGodsAlly>d__210 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCard targetCard; //Field offset: 0x20
		[Nullable(0)]
		private IBattleCard <card>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExecuteTriggerTurnGodsEnemy>d__209 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private IBattleCard <card>5__2; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExecuteTriggerTurnGuildBoss>d__218 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass218_0 <>8__1; //Field offset: 0x20
		[Nullable(0)]
		private IBattleCard <card>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GiveCardGuildBoss>d__216 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GiveCards>d__205 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public BattleTeamType team; //Field offset: 0x28
		public int amount; //Field offset: 0x2C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IBattleCard> <>7__wrap1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<ValueTuple<Boolean, Int32>> <>u__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Int32> <>u__3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GiveCardsGods>d__212 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<Boolean, Int32>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public BattleTeamType team; //Field offset: 0x28
		public int amount; //Field offset: 0x2C
		[Nullable(0)]
		private Awaiter<Int32> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GiveCardsGuildBoss>d__214 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<Boolean, Int32>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public BattleTeamType team; //Field offset: 0x28
		public int amount; //Field offset: 0x2C
		[Nullable(0)]
		private Awaiter<Int32> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <IsLeadersAlive>d__198 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		private bool <isFirstLeaderAlive>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <KillAllCards>d__202 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public BattleTeamType teamType; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LeaveGame>d__200 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x10
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <NextTurn>d__168 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessGuildBoss>d__215 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public int amount; //Field offset: 0x28
		private int <count>5__2; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartMove>d__183 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCard attackCard; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCard targetCard; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Int32> <>u__3; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TransferTurn>d__169 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		private int <battleStage>5__2; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IBattleCard> <>7__wrap2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryContinueFight>d__184 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x10
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Int32> <>u__2; //Field offset: 0x28
		private Awaiter <>u__3; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Wait>d__175 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		public bool delay; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitDeliveryEffectInProgress>d__174 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForEndOfFrame>d__178 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForMoveStarted>d__170 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForRedealCards>d__181 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitWhile>d__177 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogics <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Func<Boolean> predicate; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const int GiveCardDelay = 150; //Field offset: 0x0
	public const int DeadDelay = 850; //Field offset: 0x0
	public const int StartDelay = 500; //Field offset: 0x0
	public const int BaseDelay = 250; //Field offset: 0x0
	[CompilerGenerated]
	private CancellationTokenSource <CancellationToken>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsPauseMove>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <StopEveryTurn>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private Action OnTurnStarted; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IFeatureApplication <FeatureApplication>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IFeatureCampaign <FeatureCampaign>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IFeatureDungeons <FeatureDungeons>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IFeatureTutorial <FeatureTutorial>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IFeatureAdRewards <FeatureAdRewards>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IFeatureAutoGrinding <FeatureAutoGrinding>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IFeatureBattle <FeatureBattle>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IFeatureTower <FeatureTower>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IFeatureCardCollection <FeatureCardCollection>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IFeatureCardInfo <FeatureCardInfo>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IFeaturePreBattleWindows <FeaturePreBattleWindows>k__BackingField; //Field offset: 0x78
	private readonly BattleLogicsAI _ai; //Field offset: 0x80
	private readonly BattleLogicsFields _fields; //Field offset: 0x88
	private readonly BattleLogicsDelivery _delivery; //Field offset: 0x90
	private readonly BattleLogicsTrigger _trigger; //Field offset: 0x98
	private readonly BattleLogicsUtils _utils; //Field offset: 0xA0
	private readonly BattleLogicsAutoplay _autoplay; //Field offset: 0xA8
	private readonly BattleLogicsAds _ads; //Field offset: 0xB0
	private BattleLogs _battleLogs; //Field offset: 0xB8
	private int _battleCardID; //Field offset: 0xC0
	private ObscuredBool _gameStarted; //Field offset: 0xC4
	private ObscuredInt _gameFinished; //Field offset: 0xD0
	private ObscuredInt _turnNumber; //Field offset: 0xE4
	private ObscuredInt _turnNumberAutoplay; //Field offset: 0xF8
	private ObscuredInt _allyTurnNumber; //Field offset: 0x10C
	private ObscuredBool _isLeave; //Field offset: 0x120
	[CompilerGenerated]
	private Dictionary<String, Single> <DeliveryEffectsInProgress>k__BackingField; //Field offset: 0x130
	public ObscuredInt BaseAttackInProgress; //Field offset: 0x138
	public ObscuredInt GivesCardsInProgress; //Field offset: 0x14C
	private ObscuredBool _moveAvailable; //Field offset: 0x160
	private ObscuredBool _staticTriggerRepeat; //Field offset: 0x16C
	private ObscuredInt _deadCardInProgress; //Field offset: 0x178
	[CompilerGenerated]
	private BattleTeamType <CurrentTeamTurnFirst>k__BackingField; //Field offset: 0x18C
	[CompilerGenerated]
	private BattleTeamType <CurrentTeamTurnSecond>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private IReadOnlyList<IBattleCard> <StartCardsAlly>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private IReadOnlyList<IBattleCard> <StartCardsEnemy>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private bool <IsBothTeamControl>k__BackingField; //Field offset: 0x1A8
	private ObscuredBool _isAttackAnimation; //Field offset: 0x1AC
	private ObscuredBool _blockGiveCardsAlly; //Field offset: 0x1B8
	private ObscuredBool _blockGiveCardsEnemy; //Field offset: 0x1C4
	private DateTime _timeStartBattle; //Field offset: 0x1D0
	private BigNumber _mageLuckCycleAlly; //Field offset: 0x1D8
	private BigNumber _mageLuckCycleEnemy; //Field offset: 0x1E8
	private BigNumber _attackCardMageLuckValue; //Field offset: 0x1F8
	[Nullable(2)]
	private IBattleCard _allyRogueTarget; //Field offset: 0x208
	[Nullable(2)]
	private IBattleCard _enemyRogueTarget; //Field offset: 0x210

	public override event Action OnTurnStarted
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IBattleLogicsAI AI
	{
		 get { } //Length: 8
	}

	public override int AllTurnNumber
	{
		 get { } //Length: 100
	}

	public private override int AllyTurnNumber
	{
		 get { } //Length: 52
		private set { } //Length: 68
	}

	public override IBattleLogicsAutoplay Autoplay
	{
		 get { } //Length: 8
	}

	public override int BattleCardID
	{
		 get { } //Length: 20
	}

	public override IBattleLogs BattleLogs
	{
		 get { } //Length: 8
	}

	public override bool BlockGiveCardsAlly
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	public override bool BlockGiveCardsEnemy
	{
		 get { } //Length: 20
		 set { } //Length: 40
	}

	public private override CancellationTokenSource CancellationToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BattleTeamType CurrentTeamTurnFirst
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BattleTeamType CurrentTeamTurnSecond
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override int DeadCardInProgress
	{
		 get { } //Length: 52
		 set { } //Length: 68
	}

	public override IBattleLogicsDelivery Delivery
	{
		 get { } //Length: 8
	}

	public private Dictionary<String, Single> DeliveryEffectsInProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public IFeatureAdRewards FeatureAdRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFeatureApplication FeatureApplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IFeatureAutoGrinding FeatureAutoGrinding
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFeatureBattle FeatureBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFeatureCampaign FeatureCampaign
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFeatureCardCollection FeatureCardCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFeatureCardInfo FeatureCardInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IFeatureDungeons FeatureDungeons
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IFeaturePreBattleWindows FeaturePreBattleWindows
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IFeatureTower FeatureTower
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IFeatureTutorial FeatureTutorial
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IBattleLogicsFields Fields
	{
		 get { } //Length: 8
	}

	public private override int GameFinished
	{
		 get { } //Length: 48
		private set { } //Length: 64
	}

	public override GameMode GameMode
	{
		 get { } //Length: 164
	}

	public private override bool GameStarted
	{
		 get { } //Length: 20
		private set { } //Length: 36
	}

	public override bool IsAttackAnimation
	{
		 get { } //Length: 20
		 set { } //Length: 40
	}

	public private override bool IsBothTeamControl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsLeave
	{
		 get { } //Length: 20
		private set { } //Length: 36
	}

	public override bool IsPauseMove
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public private override bool MoveAvailable
	{
		 get { } //Length: 20
		private set { } //Length: 36
	}

	public private override IReadOnlyList<IBattleCard> StartCardsAlly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private override IReadOnlyList<IBattleCard> StartCardsEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override bool StaticTriggerRepeat
	{
		 get { } //Length: 20
		 set { } //Length: 40
	}

	public override bool StopEveryTurn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public int TargetStage
	{
		 get { } //Length: 380
	}

	public override IBattleLogicsTrigger Trigger
	{
		 get { } //Length: 8
	}

	public private override int TurnNumber
	{
		 get { } //Length: 48
		private set { } //Length: 64
	}

	public private override int TurnNumberAutoplay
	{
		 get { } //Length: 52
		private set { } //Length: 68
	}

	public override IBattleLogicsUtils Utils
	{
		 get { } //Length: 8
	}

	public BattleLogics() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <CheckSkipTurn>b__204_1(IBattleCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <CheckSkipTurn>b__204_2(IBattleCard c) { }

	[CompilerGenerated]
	private bool <StartMove>b__183_0() { }

	[CompilerGenerated]
	private bool <WaitDeliveryEffectInProgress>b__174_0() { }

	[CompilerGenerated]
	public override void add_OnTurnStarted(Action value) { }

	[AsyncStateMachine(typeof(<AdResurrect>d__201))]
	public override UniTask AdResurrect(IBattleCard card, RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<BattleBegin>d__179))]
	private UniTask BattleBegin() { }

	[AsyncStateMachine(typeof(<BattleBeginGiveCards>d__180))]
	private UniTask BattleBeginGiveCards() { }

	[AsyncStateMachine(typeof(<BattleBeginGiveCardsGuildBoss>d__213))]
	[NullableContext(0)]
	private UniTask<Boolean> BattleBeginGiveCardsGuildBoss() { }

	private bool BlockGiveCardsByTeam(BattleTeamType teamType) { }

	private void CalculateMageLuck(IBattleCard card) { }

	private bool CheckContinueTurn(BattleTeamType team) { }

	private bool CheckGameIsEnd() { }

	private bool CheckGameIsLose() { }

	private bool CheckGameIsWin() { }

	[AsyncStateMachine(typeof(<CheckLeaderIsAlive>d__199))]
	[NullableContext(0)]
	private UniTask<Boolean> CheckLeaderIsAlive(BattleTeamType teamType) { }

	private bool CheckSkipTurn(BattleTeamType team) { }

	[AsyncStateMachine(typeof(<Delay>d__176))]
	[NullableContext(0)]
	public override UniTask<Boolean> Delay(int millisecondsDelay, bool ignoreTimeScale = false) { }

	[AsyncStateMachine(typeof(<ExecuteAfterAltarActivationTrigger>d__211))]
	private UniTask ExecuteAfterAltarActivationTrigger(BattleTeamType teamType) { }

	[AsyncStateMachine(typeof(<ExecuteRogueDaggers>d__194))]
	private UniTask ExecuteRogueDaggers() { }

	[AsyncStateMachine(typeof(<ExecuteTriggerTurnGodsAlly>d__210))]
	public override UniTask ExecuteTriggerTurnGodsAlly(IBattleCard targetCard) { }

	[AsyncStateMachine(typeof(<ExecuteTriggerTurnGodsEnemy>d__209))]
	private UniTask ExecuteTriggerTurnGodsEnemy() { }

	[AsyncStateMachine(typeof(<ExecuteTriggerTurnGuildBoss>d__218))]
	private UniTask ExecuteTriggerTurnGuildBoss() { }

	protected virtual void Finalize() { }

	public override IBattleLogicsAI get_AI() { }

	public override int get_AllTurnNumber() { }

	public override int get_AllyTurnNumber() { }

	public override IBattleLogicsAutoplay get_Autoplay() { }

	public override int get_BattleCardID() { }

	public override IBattleLogs get_BattleLogs() { }

	public override bool get_BlockGiveCardsAlly() { }

	public override bool get_BlockGiveCardsEnemy() { }

	[CompilerGenerated]
	public override CancellationTokenSource get_CancellationToken() { }

	[CompilerGenerated]
	public override BattleTeamType get_CurrentTeamTurnFirst() { }

	[CompilerGenerated]
	public override BattleTeamType get_CurrentTeamTurnSecond() { }

	public override int get_DeadCardInProgress() { }

	public override IBattleLogicsDelivery get_Delivery() { }

	[CompilerGenerated]
	public Dictionary<String, Single> get_DeliveryEffectsInProgress() { }

	[CompilerGenerated]
	public IFeatureAdRewards get_FeatureAdRewards() { }

	[CompilerGenerated]
	public override IFeatureApplication get_FeatureApplication() { }

	[CompilerGenerated]
	public IFeatureAutoGrinding get_FeatureAutoGrinding() { }

	[CompilerGenerated]
	public override IFeatureBattle get_FeatureBattle() { }

	[CompilerGenerated]
	public override IFeatureCampaign get_FeatureCampaign() { }

	[CompilerGenerated]
	public override IFeatureCardCollection get_FeatureCardCollection() { }

	[CompilerGenerated]
	public override IFeatureCardInfo get_FeatureCardInfo() { }

	[CompilerGenerated]
	public IFeatureDungeons get_FeatureDungeons() { }

	[CompilerGenerated]
	public IFeaturePreBattleWindows get_FeaturePreBattleWindows() { }

	[CompilerGenerated]
	public IFeatureTower get_FeatureTower() { }

	[CompilerGenerated]
	public override IFeatureTutorial get_FeatureTutorial() { }

	public override IBattleLogicsFields get_Fields() { }

	public override int get_GameFinished() { }

	public override GameMode get_GameMode() { }

	public override bool get_GameStarted() { }

	public override bool get_IsAttackAnimation() { }

	[CompilerGenerated]
	public override bool get_IsBothTeamControl() { }

	public override bool get_IsLeave() { }

	[CompilerGenerated]
	public bool get_IsPauseMove() { }

	public override bool get_MoveAvailable() { }

	[CompilerGenerated]
	public override IReadOnlyList<IBattleCard> get_StartCardsAlly() { }

	[CompilerGenerated]
	public override IReadOnlyList<IBattleCard> get_StartCardsEnemy() { }

	public override bool get_StaticTriggerRepeat() { }

	[CompilerGenerated]
	public bool get_StopEveryTurn() { }

	public int get_TargetStage() { }

	public override IBattleLogicsTrigger get_Trigger() { }

	public override int get_TurnNumber() { }

	public override int get_TurnNumberAutoplay() { }

	public override IBattleLogicsUtils get_Utils() { }

	private IBattleCard GetRogueDaggerTarget(IReadOnlyList<IBattleCard> cards) { }

	private IEnumerable<IBattleCard> GetSummonInProgressCards() { }

	[AsyncStateMachine(typeof(<GiveCardGuildBoss>d__216))]
	private UniTask GiveCardGuildBoss() { }

	[AsyncStateMachine(typeof(<GiveCards>d__205))]
	[NullableContext(0)]
	private UniTask<Int32> GiveCards(BattleTeamType team, int amount = -1) { }

	[AsyncStateMachine(typeof(<GiveCardsGods>d__212))]
	[NullableContext(0)]
	private UniTask<ValueTuple`2<Boolean, Int32>> GiveCardsGods(BattleTeamType team, int amount) { }

	[AsyncStateMachine(typeof(<GiveCardsGuildBoss>d__214))]
	[NullableContext(0)]
	private UniTask<ValueTuple`2<Boolean, Int32>> GiveCardsGuildBoss(BattleTeamType team, int amount) { }

	private void GodsAllyMoveStarted() { }

	private bool InProgress() { }

	public override bool InProgressBaseAttack() { }

	public override bool InProgressGivesCards() { }

	public override bool IsGodsRestart() { }

	[AsyncStateMachine(typeof(<IsLeadersAlive>d__198))]
	[NullableContext(0)]
	private UniTask<Boolean> IsLeadersAlive() { }

	private bool IsMageLuck() { }

	[NullableContext(2)]
	public override bool IsValidRogueDaggerTarget(IBattleCard card) { }

	private bool IsVisualEffectsInProgress() { }

	[AsyncStateMachine(typeof(<KillAllCards>d__202))]
	[NullableContext(0)]
	private UniTask<Boolean> KillAllCards(BattleTeamType teamType) { }

	[AsyncStateMachine(typeof(<LeaveGame>d__200))]
	public override UniTaskVoid LeaveGame() { }

	[AsyncStateMachine(typeof(<NextTurn>d__168))]
	[NullableContext(0)]
	private UniTask<Boolean> NextTurn() { }

	[AsyncStateMachine(typeof(<ProcessGuildBoss>d__215))]
	[NullableContext(0)]
	private UniTask<Int32> ProcessGuildBoss(int amount = -1) { }

	[CompilerGenerated]
	public override void remove_OnTurnStarted(Action value) { }

	public override void Reset(bool isDisposeReset = false) { }

	private void ResetRogueTargets() { }

	private void set_AllyTurnNumber(int value) { }

	public override void set_BlockGiveCardsAlly(bool value) { }

	public override void set_BlockGiveCardsEnemy(bool value) { }

	[CompilerGenerated]
	private void set_CancellationToken(CancellationTokenSource value) { }

	[CompilerGenerated]
	private void set_CurrentTeamTurnFirst(BattleTeamType value) { }

	[CompilerGenerated]
	private void set_CurrentTeamTurnSecond(BattleTeamType value) { }

	public override void set_DeadCardInProgress(int value) { }

	[CompilerGenerated]
	private void set_DeliveryEffectsInProgress(Dictionary<String, Single> value) { }

	private void set_GameFinished(int value) { }

	private void set_GameStarted(bool value) { }

	public override void set_IsAttackAnimation(bool value) { }

	[CompilerGenerated]
	private void set_IsBothTeamControl(bool value) { }

	private void set_IsLeave(bool value) { }

	[CompilerGenerated]
	public override void set_IsPauseMove(bool value) { }

	private void set_MoveAvailable(bool value) { }

	[CompilerGenerated]
	private void set_StartCardsAlly(IReadOnlyList<IBattleCard> value) { }

	[CompilerGenerated]
	private void set_StartCardsEnemy(IReadOnlyList<IBattleCard> value) { }

	public override void set_StaticTriggerRepeat(bool value) { }

	[CompilerGenerated]
	public override void set_StopEveryTurn(bool value) { }

	private void set_TurnNumber(int value) { }

	private void set_TurnNumberAutoplay(int value) { }

	private void SetRogueDaggerTarget(IReadOnlyList<IBattleCard> cards, IBattleCard targetCard) { }

	public override void StartBattle(bool randomTeamFirst = false) { }

	public void StartMove(IBattleMoveResult move) { }

	[AsyncStateMachine(typeof(<StartMove>d__183))]
	public override UniTaskVoid StartMove(IBattleCard attackCard, IBattleCard targetCard) { }

	[AsyncStateMachine(typeof(<TransferTurn>d__169))]
	private UniTask TransferTurn() { }

	[AsyncStateMachine(typeof(<TryContinueFight>d__184))]
	public override UniTaskVoid TryContinueFight() { }

	private void TurnCompletedGuildBoss() { }

	[NullableContext(2)]
	private void UpdateRogueDaggers(IBattleCard targetCard = null) { }

	private void ValidateRogueTarget(BattleTeamType teamType, IReadOnlyList<IBattleCard> cards) { }

	[AsyncStateMachine(typeof(<Wait>d__175))]
	[NullableContext(0)]
	public override UniTask<Boolean> Wait(bool delay = true) { }

	[AsyncStateMachine(typeof(<WaitDeliveryEffectInProgress>d__174))]
	[NullableContext(0)]
	public override UniTask<Boolean> WaitDeliveryEffectInProgress() { }

	[AsyncStateMachine(typeof(<WaitForEndOfFrame>d__178))]
	[NullableContext(0)]
	public override UniTask<Boolean> WaitForEndOfFrame() { }

	[AsyncStateMachine(typeof(<WaitForMoveStarted>d__170))]
	private UniTask WaitForMoveStarted() { }

	[AsyncStateMachine(typeof(<WaitForRedealCards>d__181))]
	private UniTask WaitForRedealCards() { }

	[AsyncStateMachine(typeof(<WaitWhile>d__177))]
	[NullableContext(0)]
	public override UniTask<Boolean> WaitWhile(Func<Boolean> predicate) { }

}

