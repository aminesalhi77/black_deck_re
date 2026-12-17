namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardState : IBattleCardState
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCardEffect, Int32> <>9__50_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__50_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCardEffect, Int32> <>9__51_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCardEffect, BigNumber> <>9__51_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__58_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__58_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IBattleCardAbilityBase, Boolean> <>9__75_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__75_1; //Field offset: 0x40
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__77_1; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__77_2; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__81_0; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__83_0; //Field offset: 0x60
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__98_0; //Field offset: 0x68
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__98_1; //Field offset: 0x70
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__98_2; //Field offset: 0x78
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__98_3; //Field offset: 0x80
		[Nullable(0)]
		public static Func<IBattleCardAbilityBase, Boolean> <>9__104_0; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__110_0; //Field offset: 0x90
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__111_0; //Field offset: 0x98
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__111_1; //Field offset: 0xA0
		[Nullable(0)]
		public static Func<BattleCardAbilityBase, Boolean> <>9__133_0; //Field offset: 0xA8
		[Nullable(0)]
		public static Func<IBattleCardEffect, Int32> <>9__187_0; //Field offset: 0xB0
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__202_0; //Field offset: 0xB8
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__208_0; //Field offset: 0xC0
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__208_1; //Field offset: 0xC8
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__210_0; //Field offset: 0xD0
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__211_0; //Field offset: 0xD8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__212_0; //Field offset: 0xE0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__212_1; //Field offset: 0xE8
		[Nullable(0)]
		public static Func<IBattleCardAbilityBase, Boolean> <>9__227_0; //Field offset: 0xF0
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__232_0; //Field offset: 0xF8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__236_2; //Field offset: 0x100
		[Nullable(0)]
		public static Func<IBattleCardEffect, AbilityType> <>9__236_4; //Field offset: 0x108
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<BattleCardAbilityBase> <>9__239_0; //Field offset: 0x110
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__239_1; //Field offset: 0x118
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__246_0; //Field offset: 0x120
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__246_1; //Field offset: 0x128
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__246_2; //Field offset: 0x130
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IBattleCardEffect> <>9__246_3; //Field offset: 0x138
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__250_0; //Field offset: 0x140

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ApplyEffect>b__202_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <CheckLimitEffectValue>b__210_0(IBattleCardEffect e) { }

		internal bool <CheckPhaseOutEffect>b__212_0(IBattleCardEffect e) { }

		internal bool <CheckPhaseOutEffect>b__212_1(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <CheckRogueDaggersBalance>b__111_0(IBattleCard c) { }

		[NullableContext(0)]
		internal BigNumber <CheckRogueDaggersBalance>b__111_1(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <get_HasBossShield>b__77_1(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <get_HasBossShield>b__77_2(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <get_HasGodPhaseOut>b__83_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <get_HasPhaseOut>b__81_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <get_IsCanAttack>b__75_0(IBattleCardAbilityBase a) { }

		[NullableContext(0)]
		internal bool <get_IsCanAttack>b__75_1(IBattleCard c) { }

		internal bool <GetBalance>b__110_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal int <GetBestEffectByType>b__50_0(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal bool <GetBestEffectByType>b__50_1(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal int <GetBestResurrectEffects>b__51_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal BigNumber <GetBestResurrectEffects>b__51_1(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <GetElementAbilities>b__104_0(IBattleCardAbilityBase e) { }

		[NullableContext(0)]
		internal bool <GetWorkingAbilities>b__58_0(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal bool <GetWorkingAbilities>b__58_1(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal bool <IsActiveStealthFX>b__98_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <IsActiveStealthFX>b__98_1(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <IsActiveStealthFX>b__98_2(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <IsActiveStealthFX>b__98_3(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <IsLimitEffectValueReached>b__211_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <IsSecondWindAvailable>b__232_0(IBattleCardEffect e) { }

		internal bool <Resurrect>b__239_0(BattleCardAbilityBase ability) { }

		internal bool <Resurrect>b__239_1(IBattleCardEffect x) { }

		internal bool <SecondWind>b__236_2(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal AbilityType <SecondWind>b__236_4(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <SetStatus>b__250_0(IBattleCardEffect e) { }

		[NullableContext(0)]
		internal bool <Setup>b__133_0(BattleCardAbilityBase ability) { }

		internal bool <TransformationAsync>b__246_0(IBattleCardEffect e) { }

		internal bool <TransformationAsync>b__246_1(IBattleCardEffect e) { }

		internal bool <TransformationAsync>b__246_2(IBattleCardEffect e) { }

		internal bool <TransformationAsync>b__246_3(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal int <TurnCompleted>b__187_0(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal bool <UpdateEffects>b__208_0(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal bool <UpdateEffects>b__208_1(IBattleCardEffect x) { }

		[NullableContext(0)]
		internal bool <UpdateUI>b__227_0(IBattleCardAbilityBase x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass103_0
	{
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x10
		public BattleCardEffectBoostType targetBoostType; //Field offset: 0x18

		public <>c__DisplayClass103_0() { }

		[NullableContext(0)]
		internal bool <IsElementAbilityModifier>b__0(IBattleCardAbilityBase ability) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass105_0
	{
		[Nullable(0)]
		public IBattleCardAbilityBase ability; //Field offset: 0x10

		public <>c__DisplayClass105_0() { }

		[NullableContext(0)]
		internal bool <IsWorkingAbility>b__0(IBattleCardAbilityBase a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass209_0
	{
		[Nullable(0)]
		public IBattleCardEffect effect; //Field offset: 0x10

		public <>c__DisplayClass209_0() { }

		[NullableContext(0)]
		internal bool <RemoveDistributeAbility>b__0(KeyValuePair<BattleCardAbilityBase, IBattleCardEffect> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass235_0
	{
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigAbilityDestroy ability; //Field offset: 0x18

		public <>c__DisplayClass235_0() { }

		internal void <Destroy>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass242_0
	{
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x10
		public bool isPhaseOutGodEffect; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCardEffect phaseOutEffect; //Field offset: 0x20

		public <>c__DisplayClass242_0() { }

		internal void <PhaseOutEnd>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass246_0
	{
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigAbilityTransformation transformationConfig; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> inheritEffect; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IBattleCardEffect> damageEffects; //Field offset: 0x28

		public <>c__DisplayClass246_0() { }

		internal bool <TransformationAsync>b__5() { }

		internal bool <TransformationAsync>b__6() { }

		internal void <TransformationAsync>g__Action|4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass247_0
	{
		private struct <<SummoningAsync>g__FxCallback|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass247_0 <>4__this; //Field offset: 0x28
			private Awaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCardEffect effect; //Field offset: 0x18
		public BattleTeamType teamType; //Field offset: 0x20

		public <>c__DisplayClass247_0() { }

		internal bool <SummoningAsync>b__1() { }

		[AsyncStateMachine(typeof(<<SummoningAsync>g__FxCallback|0>d))]
		internal void <SummoningAsync>g__FxCallback|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public AbilityType type; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		[NullableContext(0)]
		internal bool <GetEffectByType>b__0(IBattleCardEffect x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		[Nullable(0)]
		public IBattleCardEffect targetEffect; //Field offset: 0x10

		public <>c__DisplayClass52_0() { }

		[NullableContext(0)]
		internal bool <ContainsEffect>b__0(IBattleCardEffect effect) { }

		[NullableContext(0)]
		internal bool <ContainsEffect>b__1(IBattleCardEffect effect) { }

		[NullableContext(0)]
		internal bool <ContainsEffect>b__2(IBattleCardEffect effect) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public AbilityType type; //Field offset: 0x10

		public <>c__DisplayClass57_0() { }

		[NullableContext(0)]
		internal bool <GetAbilitiesByType>b__0(BattleCardAbilityBase x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_0
	{
		[Nullable(0)]
		public IBattleLogics battleLogics; //Field offset: 0x10

		public <>c__DisplayClass77_0() { }

		[NullableContext(0)]
		internal bool <get_HasBossShield>b__0(IBattleCard c) { }

	}

	[CompilerGenerated]
	private struct <ChangeControlAsync>d__249 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCardEffect effect; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Dead>d__238 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		public bool delay; //Field offset: 0x20
		public bool exile; //Field offset: 0x21
		public bool shakeUI; //Field offset: 0x22
		public bool stealth; //Field offset: 0x23
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Dying>d__237 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetAllTags>d__143 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<IBattleCardEffect> <>7__wrap2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<String> <>7__wrap3; //Field offset: 0x50

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetAllTags>d__143(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <GodRestart>d__193 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		public bool delay; //Field offset: 0x20
		public bool exile; //Field offset: 0x21
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SecondWind>d__236 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SummoningAsync>d__247 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCardEffect effect; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass247_0 <>8__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TransformationAsync>d__246 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardState <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass246_0 <>8__1; //Field offset: 0x20
		[Nullable(0)]
		public IBattleCardEffect effect; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LightningEffectTag = "LightningEffect"; //Field offset: 0x0
	private const string SporeEffectTag = "SporeEffect"; //Field offset: 0x0
	private const string ShocableAbilityTag = "ShockableAbility"; //Field offset: 0x0
	private const string ShockableEffectTag = "ShockableEffect"; //Field offset: 0x0
	private const string SuppressLightningEffectTag = "SuppressLightningEffect"; //Field offset: 0x0
	private BigNumber _strengthStart; //Field offset: 0x10
	private BigNumber _strengthMax; //Field offset: 0x20
	private BigNumber _strengthCurrent; //Field offset: 0x30
	private BigNumber _accuracyModifier; //Field offset: 0x40
	private BigNumber _spellBlockModifier; //Field offset: 0x50
	private BigNumber _criticalChanceModifier; //Field offset: 0x60
	private BigNumber _criticalDamageModifier; //Field offset: 0x70
	private BigNumber _antiCriticalChanceModifier; //Field offset: 0x80
	private BigNumber _antiCriticalDamageModifier; //Field offset: 0x90
	private BigNumber _evasionCycle; //Field offset: 0xA0
	private readonly List<IConfigAbilityBase> _setsAbilities; //Field offset: 0xB0
	private readonly List<BattleCardAbilityBase> _abilities; //Field offset: 0xB8
	private readonly List<IBattleCardEffect> _effects; //Field offset: 0xC0
	private readonly List<IBattleCardEffect> _cacheEffects; //Field offset: 0xC8
	private readonly Dictionary<BattleCardAbilityBase, IBattleCardEffect> _distributed; //Field offset: 0xD0
	private readonly HashSet<Guid> _statuses; //Field offset: 0xD8
	private readonly HashSet<Guid> _cacheStatuses; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IBattleCard <Card>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private BigNumber <DeckPower>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private BattleCardStateType <StateType>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private BigNumber <ReceivedDamage>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private BigNumber <CausedDamage>k__BackingField; //Field offset: 0x118
	private int _waitCounter; //Field offset: 0x128
	private bool _needUpdateTags; //Field offset: 0x12C
	private readonly List<String> _cardTags; //Field offset: 0x130
	private bool _equalizerIsUpdate; //Field offset: 0x138
	private bool _deadTriggerExecuted; //Field offset: 0x139
	private BigNumber _equalizer; //Field offset: 0x140
	private BigNumber _buffValue; //Field offset: 0x150
	private bool _isPhaseOutEffect; //Field offset: 0x160
	private bool _isGodRestartProcess; //Field offset: 0x161
	private bool _isDying; //Field offset: 0x162
	private int _summonCount; //Field offset: 0x164
	private int _visualEffectCount; //Field offset: 0x168
	private bool _isSecondWindProcess; //Field offset: 0x16C
	private bool _isSecondWindExecuted; //Field offset: 0x16D
	private bool _isRogueMark; //Field offset: 0x16E
	private readonly List<IBattleCardEffect> _transformativeEffects; //Field offset: 0x170
	[CompilerGenerated]
	private IBattleCard <LastAttackedCard>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private IBattleCard <LastAttackingCard>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private IBattleCard <LastAttackedTarget>k__BackingField; //Field offset: 0x188
	private bool _isUiResurrectBlocked; //Field offset: 0x190
	private int _resurrectCount; //Field offset: 0x194
	private int _resurrectTurn; //Field offset: 0x198
	private BigNumber _resurrectStrength; //Field offset: 0x1A0
	[CompilerGenerated]
	private int <ResurrectTurnUi>k__BackingField; //Field offset: 0x1B0
	private bool _fxIsPlayed; //Field offset: 0x1B4

	public override AttackTypes AttackTypeModified
	{
		 get { } //Length: 436
	}

	public override BigNumber BuffPower
	{
		 get { } //Length: 1804
	}

	private IBattleCard Card
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public private override BigNumber CausedDamage
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 20
	}

	private float DamageMultiplier
	{
		private get { } //Length: 500
	}

	public private override BigNumber DeckPower
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override BigNumber Evasion
	{
		 get { } //Length: 696
	}

	public override bool HasBossShield
	{
		 get { } //Length: 1932
	}

	public override bool HasBossShieldEffect
	{
		 get { } //Length: 80
	}

	public override bool HasFocus
	{
		 get { } //Length: 80
	}

	public override bool HasGodPhaseOut
	{
		 get { } //Length: 252
	}

	public override bool HasPhaseOut
	{
		 get { } //Length: 252
	}

	public override bool HasPiercing
	{
		 get { } //Length: 80
	}

	public override bool HasRogueDagger
	{
		 get { } //Length: 80
	}

	public override bool HasShield
	{
		 get { } //Length: 80
	}

	public override bool HasStealth
	{
		 get { } //Length: 80
	}

	public override bool HasTrample
	{
		 get { } //Length: 80
	}

	private bool InAction
	{
		private get { } //Length: 48
	}

	public override bool IsCanAttack
	{
		 get { } //Length: 3968
	}

	public override bool IsCanBeResurrected
	{
		 get { } //Length: 300
	}

	public override bool IsDead
	{
		 get { } //Length: 40
	}

	public override bool IsEvasion
	{
		 get { } //Length: 800
	}

	public override bool IsPriorityTarget
	{
		 get { } //Length: 120
	}

	public override bool IsReady
	{
		 get { } //Length: 36
	}

	public override bool IsRogueMark
	{
		 get { } //Length: 8
	}

	public override bool IsSummonInProgress
	{
		 get { } //Length: 16
	}

	public override bool IsVisualEffectsInProgress
	{
		 get { } //Length: 16
	}

	public override IBattleCard LastAttackedCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override IBattleCard LastAttackedTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override IBattleCard LastAttackingCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override IConfigAbilityModifyAttackPattern ModifyAttackEffect
	{
		 get { } //Length: 1372
	}

	private float RangedMultiplier
	{
		private get { } //Length: 924
	}

	public private override BigNumber ReceivedDamage
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 20
	}

	public private override int ResurrectTurnUi
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BattleCardStateType StateType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BigNumber StrengthCurrent
	{
		 get { } //Length: 12
		private set { } //Length: 172
	}

	public private override BigNumber StrengthMax
	{
		 get { } //Length: 12
		private set { } //Length: 172
	}

	public override BigNumber StrengthModified
	{
		 get { } //Length: 1052
	}

	public private BigNumber StrengthStart
	{
		 get { } //Length: 12
		private set { } //Length: 172
	}

	public override IReadOnlyList<IBattleCardEffect> SuppressedEffects
	{
		 get { } //Length: 8
	}

	public override BigNumber TakenDamage
	{
		 get { } //Length: 892
	}

	public override IReadOnlyList<IBattleCardEffect> TransformativeEffects
	{
		 get { } //Length: 8
	}

	public BattleCardState(BattleCard card) { }

	[CompilerGenerated]
	private bool <Dead>b__238_1() { }

	[CompilerGenerated]
	private void <Dead>g__Action|238_0() { }

	[CompilerGenerated]
	private bool <Dying>b__237_1() { }

	[CompilerGenerated]
	private bool <Dying>b__237_2() { }

	[CompilerGenerated]
	private void <Dying>g__Action|237_0() { }

	[CompilerGenerated]
	private bool <PhaseOutStart>b__240_0(IBattleCardEffect e) { }

	[CompilerGenerated]
	private bool <PhaseOutStart>b__240_1(IBattleCardEffect e) { }

	[CompilerGenerated]
	private bool <PhaseOutStart>b__240_2(IBattleCardEffect e) { }

	[CompilerGenerated]
	private bool <PhaseOutStart>b__240_3(IBattleCardEffect e) { }

	[CompilerGenerated]
	private void <Resurrect>g__Action|239_2() { }

	[CompilerGenerated]
	private bool <SecondWind>b__236_0() { }

	[CompilerGenerated]
	private bool <SecondWind>b__236_1() { }

	[CompilerGenerated]
	private void <SecondWind>g__Action|236_3() { }

	[CompilerGenerated]
	private void <SupportBuff>g__FxCallBack|204_0() { }

	[CompilerGenerated]
	private void <SupportParry>g__FxCallBack|206_0() { }

	[CompilerGenerated]
	private void <SupportPurify>g__FxCallBack|205_0() { }

	[CompilerGenerated]
	private void <UseAbilityFX>b__230_0() { }

	private void AddAbility(IAbilitiesObjects abilities) { }

	public override void AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source) { }

	public override IBattleCardAbilityBase AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source, IBattleCardEffect effectDistribute) { }

	public override void AddCausedDamage(BigNumber damage) { }

	private void AddEffect(IBattleCardEffect effect) { }

	public override void AddEffect(IBattleCardEffect effect, out bool isBlock) { }

	public override IBattleCardDamageInfo AddEffects(List<IBattleCardEffect> effects) { }

	public override void AddReceivedDamage(BigNumber damage) { }

	public override void AddTransformativeEffect(IBattleCardEffect effect) { }

	public override BigNumber ApplyEffect(IBattleCardEffect effect, bool triggerInvoke = true) { }

	private void ApplyModifier(IStageCardsConfig config) { }

	private BigNumber CalculateCriticalDamagePercent(IBattleCardEffect effect) { }

	private void ChangeControl(IBattleCardEffect effect) { }

	[AsyncStateMachine(typeof(<ChangeControlAsync>d__249))]
	private UniTask ChangeControlAsync(IBattleCardEffect effect, CancellationToken token) { }

	private void ChangeStateFX(bool state, CardCanvasEffectsType fx) { }

	private void ChargeAltar(IBattleCardEffect effect) { }

	private bool CheckIsDead() { }

	private void CheckLimitEffectValue(BigNumber targetPower) { }

	public override void CheckPhaseOut(AbilityPhaseOutType phaseOutType) { }

	private void CheckPhaseOutEffect() { }

	public override void CheckResurrect() { }

	[NullableContext(2)]
	private double CheckRogueDaggersBalance(IBattleCard target, double attackBalance) { }

	private bool CheckShockableEffect(IBattleCardEffect effect) { }

	public override void ClearAbility() { }

	private bool ContainsEffect(IBattleCardEffect targetEffect) { }

	[AsyncStateMachine(typeof(<Dead>d__238))]
	public override UniTask Dead(bool delay = true, bool exile = false, bool stealth = false, bool shakeUI = true) { }

	private void Destroy(IBattleCardEffect effect) { }

	private void DispelEffects(List<IBattleCardEffect> effects, IBattleCardEffect dispelEffect, IConfigAbilityDispel config) { }

	private void DispelEffects(IBattleCardEffect dispelEffect) { }

	[AsyncStateMachine(typeof(<Dying>d__237))]
	private UniTask Dying() { }

	private bool EffectIsBlocked(IBattleCardEffect effect) { }

	public void EffectSuppressTurnCompleted(AbilityDurationType durationType) { }

	public override void EffectTurnCompleted(AbilityDurationType durationType) { }

	public override void EnableRogueMark(bool isEnabled) { }

	public override void ForceWaitCounterApply(int count = 1) { }

	private BattleCardAbilityBase GenerateAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source) { }

	public override AttackTypes get_AttackTypeModified() { }

	public override BigNumber get_BuffPower() { }

	[CompilerGenerated]
	private IBattleCard get_Card() { }

	[CompilerGenerated]
	public override BigNumber get_CausedDamage() { }

	private float get_DamageMultiplier() { }

	[CompilerGenerated]
	public override BigNumber get_DeckPower() { }

	public override BigNumber get_Evasion() { }

	public override bool get_HasBossShield() { }

	public override bool get_HasBossShieldEffect() { }

	public override bool get_HasFocus() { }

	public override bool get_HasGodPhaseOut() { }

	public override bool get_HasPhaseOut() { }

	public override bool get_HasPiercing() { }

	public override bool get_HasRogueDagger() { }

	public override bool get_HasShield() { }

	public override bool get_HasStealth() { }

	public override bool get_HasTrample() { }

	private bool get_InAction() { }

	public override bool get_IsCanAttack() { }

	public override bool get_IsCanBeResurrected() { }

	public override bool get_IsDead() { }

	public override bool get_IsEvasion() { }

	public override bool get_IsPriorityTarget() { }

	public override bool get_IsReady() { }

	public override bool get_IsRogueMark() { }

	public override bool get_IsSummonInProgress() { }

	public override bool get_IsVisualEffectsInProgress() { }

	[CompilerGenerated]
	public override IBattleCard get_LastAttackedCard() { }

	[CompilerGenerated]
	public override IBattleCard get_LastAttackedTarget() { }

	[CompilerGenerated]
	public override IBattleCard get_LastAttackingCard() { }

	public override IConfigAbilityModifyAttackPattern get_ModifyAttackEffect() { }

	private float get_RangedMultiplier() { }

	[CompilerGenerated]
	public override BigNumber get_ReceivedDamage() { }

	[CompilerGenerated]
	public override int get_ResurrectTurnUi() { }

	[CompilerGenerated]
	public override BattleCardStateType get_StateType() { }

	public override BigNumber get_StrengthCurrent() { }

	public override BigNumber get_StrengthMax() { }

	public override BigNumber get_StrengthModified() { }

	public BigNumber get_StrengthStart() { }

	public override IReadOnlyList<IBattleCardEffect> get_SuppressedEffects() { }

	public override BigNumber get_TakenDamage() { }

	public override IReadOnlyList<IBattleCardEffect> get_TransformativeEffects() { }

	public override IReadOnlyList<IBattleCardAbilityBase> GetAbilities() { }

	public override IReadOnlyList<IBattleCardAbilityBase> GetAbilitiesByType(AbilityType type) { }

	[IteratorStateMachine(typeof(<GetAllTags>d__143))]
	private IEnumerable<String> GetAllTags() { }

	public override BigNumber GetBalance(BigNumber damage, BigNumber oppositeMinHp) { }

	private IReadOnlyList<IBattleCardEffect> GetBestEffectByType(AbilityType type) { }

	private IReadOnlyList<IBattleCardEffect> GetBestResurrectEffects() { }

	public override IReadOnlyList<IBattleCardEffect> GetEffectByType(AbilityType type) { }

	public override IReadOnlyList<IBattleCardEffect> GetEffects() { }

	private IEnumerable<IBattleCardAbilityBase> GetElementAbilities() { }

	[NullableContext(2)]
	private IBattleCardEffect GetResurrectEffect() { }

	public override BigNumber GetStatsValue(AbilityStatsType statsType, bool startValue = false) { }

	public override List<String> GetTags() { }

	private IReadOnlyList<IBattleCardAbilityBase> GetWorkingAbilities(List<BattleCardAbilityBase> abilities) { }

	[AsyncStateMachine(typeof(<GodRestart>d__193))]
	private UniTask GodRestart(bool delay, bool exile) { }

	public override BattleCardEffectBoostType IsAbilityHaveModifier(IBattleCardAbilityBase ability) { }

	public override bool IsActiveStealthFX() { }

	private bool IsElementAbilityModifier(BattleCardEffectBoostType targetBoostType) { }

	private bool IsLimitEffectValueReached(IBattleCardEffect newEffect) { }

	private bool IsRemoveOnDeath(IBattleCardEffect effect) { }

	private bool IsRemoveOnTransformation(IBattleCardEffect effect) { }

	public override bool IsSecondWindAvailable() { }

	public override bool IsWorkingAbility(IBattleCardAbilityBase ability) { }

	public override BigNumber MaxDamage(BigNumber value) { }

	public override BigNumber MaxHeal(BigNumber value) { }

	private BattleCardEffectBoostType ModifyDurationCheck(IBattleCardAbilityBase ability) { }

	private BattleCardEffectBoostType ModifyValueCheck(IBattleCardAbilityBase ability) { }

	private bool NeedToUpdateUI(IReadOnlyList<IBattleCardAbilityBase> abilities, IReadOnlyList<IBattleCardEffect> effects) { }

	private void PauseEffects(List<IBattleCardEffect> effects, bool isPause) { }

	private void PhaseOutEnd(IBattleCardEffect phaseOutEffect) { }

	private void PhaseOutStart(IBattleCardEffect phaseOutEffect) { }

	private void PhaseOutStartCallback() { }

	private void PlayFX(IBattleCardEffect effect, BigNumber targetPower) { }

	private void PlayInversedFX(IBattleCardEffect effect, BigNumber targetPower) { }

	private void PrepareEvasionAbility() { }

	private void RemoveDistributeAbility(IBattleCardEffect effect) { }

	private void RemoveEffect(List<IBattleCardEffect> effects, IBattleCardEffect effect) { }

	private void RemoveEffect(IBattleCardEffect effect) { }

	private void RemoveEffects() { }

	private bool RemoveStatusEffects(List<IBattleCardEffect> effects) { }

	private void ResetEqualizer(IBattleCardEffect effect, BigNumber targetPower) { }

	private void ResetStatus() { }

	private void Resurrect() { }

	private bool ResurrectionAvailable() { }

	[AsyncStateMachine(typeof(<SecondWind>d__236))]
	private UniTask SecondWind() { }

	[CompilerGenerated]
	private void set_CausedDamage(BigNumber value) { }

	[CompilerGenerated]
	private void set_DeckPower(BigNumber value) { }

	[CompilerGenerated]
	public override void set_LastAttackedCard(IBattleCard value) { }

	[CompilerGenerated]
	public override void set_LastAttackedTarget(IBattleCard value) { }

	[CompilerGenerated]
	public override void set_LastAttackingCard(IBattleCard value) { }

	[CompilerGenerated]
	private void set_ReceivedDamage(BigNumber value) { }

	[CompilerGenerated]
	private void set_ResurrectTurnUi(int value) { }

	[CompilerGenerated]
	private void set_StateType(BattleCardStateType value) { }

	private void set_StrengthCurrent(BigNumber value) { }

	private void set_StrengthMax(BigNumber value) { }

	private void set_StrengthStart(BigNumber value) { }

	public override void SetStateType(BattleCardStateType state, bool waitCounter = false, bool force = false) { }

	private void SetStatus(AbilityType statusType) { }

	public override void Setup(IBattleCardState state) { }

	public override void Setup(BigNumber powerStart, BigNumber powerMax) { }

	public override void Setup(IConfigCard config, BigNumber deckPower, BigNumber strengthStart, BigNumber causedDamage = null) { }

	public override void SetupBalance(BigNumber balance) { }

	private void ShieldTriggered(bool isPenetrated) { }

	[AsyncStateMachine(typeof(<SummoningAsync>d__247))]
	private UniTask SummoningAsync(IBattleCardEffect effect) { }

	private void SupportBuff(IBattleCardEffect effect) { }

	private void SupportParry(IBattleCardEffect effect) { }

	private bool SupportParryCheck(IBattleCardEffect damageEffect) { }

	private void SupportPurify(IBattleCardEffect effect) { }

	private void SupportSpellCastFx(IBattleCardEffect effect, Action callback, Action animationCallBack) { }

	private bool TankArmorCheck(IBattleCardEffect effect, bool isCritical) { }

	private void Transformation(IBattleCardEffect effect) { }

	[AsyncStateMachine(typeof(<TransformationAsync>d__246))]
	private UniTask TransformationAsync(IBattleCardEffect effect) { }

	public override bool TryGetDistributedAbility(IBattleCardEffect effect, out IBattleCardAbilityBase ability) { }

	public override void TurnCompleted() { }

	public override void UpdateCardState(bool executeTrigger = false) { }

	private void UpdateEffects(List<IBattleCardEffect> add, List<IBattleCardEffect> remove, IBattleCardEffect effect, BigNumber targetPower, bool fxRevers) { }

	private void UpdateEffects(BigNumber targetPower) { }

	private void UpdateStatusEffect() { }

	public override void UpdateUI() { }

	public override void UseAbilityFX() { }

	private void VisualEffectCallback() { }

}

