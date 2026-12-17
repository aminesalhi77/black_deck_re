namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogicsUtils : IBattleLogicsUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__16_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Boolean> <>9__17_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Boolean> <>9__17_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <FirstDelay>b__16_0() { }

		internal bool <SecondDelay>b__17_0() { }

		internal bool <SecondDelay>b__17_1() { }

	}

	[CompilerGenerated]
	private struct <FirstDelay>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogicsUtils <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SecondDelay>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogicsUtils <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string _SUMMONED_TAG = "Summoned"; //Field offset: 0x0
	private const string _TRANSFORMED_TAG = "Transformed"; //Field offset: 0x0
	private const string _HEALTHY_TAG = "Healthy"; //Field offset: 0x0
	private const string _DAMAGED_TAG = "Damaged"; //Field offset: 0x0
	private const string _SKIP_BOSS_SHIELD_CHECK_TAG = "SkipBossShieldCheck"; //Field offset: 0x0
	private const string _SKIP_STEALTH_CHECK_TAG = "SkipStealthCheck"; //Field offset: 0x0
	private const string _SUMMON_FOR_ALLY_TAG = "SummonForAlly"; //Field offset: 0x0
	private const string _SUMMON_FOR_ENEMY_TAG = "SummonForEnemy"; //Field offset: 0x0
	private const string _DYING_TAG = "Dying"; //Field offset: 0x0
	private const string _IGNORE_BOSS_SHIELD = "IgnoreBossShield"; //Field offset: 0x0
	private const string _PRESERVE_ON_REINCARNATE_TAG = "PreserveOnReincarnate"; //Field offset: 0x0
	private const string _REINCARNATING_TAG = "Reincarnating"; //Field offset: 0x0
	private const string GUILD_BOSS_ENRAGE__EFFECT_TAG = "GuildBossEnrageEffect"; //Field offset: 0x0
	private const int _MIN_CRITICAL_DAMAGE_PERCENT = 150; //Field offset: 0x0
	private readonly BattleLogics _controller; //Field offset: 0x10

	public override string DamagedTag
	{
		 get { } //Length: 64
	}

	public override string DyingTag
	{
		 get { } //Length: 64
	}

	public override string GuildBossEnrageEffectTag
	{
		 get { } //Length: 64
	}

	public override string HealthyTag
	{
		 get { } //Length: 64
	}

	public override string IgnoreBossShieldTag
	{
		 get { } //Length: 64
	}

	public override int MinCriticalDamagePercent
	{
		 get { } //Length: 8
	}

	public override string PreserveOnReincarnateTag
	{
		 get { } //Length: 64
	}

	public override string ReincarnatingTag
	{
		 get { } //Length: 64
	}

	public override string SkipBossShieldCheckTag
	{
		 get { } //Length: 64
	}

	public override string SkipStealthCheckTag
	{
		 get { } //Length: 64
	}

	public override string SummonedTag
	{
		 get { } //Length: 64
	}

	public override string SummonForAllyTag
	{
		 get { } //Length: 64
	}

	public override string SummonForEnemyTag
	{
		 get { } //Length: 64
	}

	public override string TransformedTag
	{
		 get { } //Length: 64
	}

	public BattleLogicsUtils(BattleLogics controller) { }

	[AsyncStateMachine(typeof(<FirstDelay>d__16))]
	[NullableContext(0)]
	public UniTask<Boolean> FirstDelay() { }

	public override string get_DamagedTag() { }

	public override string get_DyingTag() { }

	public override string get_GuildBossEnrageEffectTag() { }

	public override string get_HealthyTag() { }

	public override string get_IgnoreBossShieldTag() { }

	public override int get_MinCriticalDamagePercent() { }

	public override string get_PreserveOnReincarnateTag() { }

	public override string get_ReincarnatingTag() { }

	public override string get_SkipBossShieldCheckTag() { }

	public override string get_SkipStealthCheckTag() { }

	public override string get_SummonedTag() { }

	public override string get_SummonForAllyTag() { }

	public override string get_SummonForEnemyTag() { }

	public override string get_TransformedTag() { }

	[NullableContext(0)]
	public override ValueTuple<AttackPattern, Int32> GetAttackPatternAndTargetCount(IBattleCard attackCard) { }

	public override bool IsMatchesTag(List<String> where, string targetTag) { }

	public override bool IsMatchesTags(List<String> where, IReadOnlyList<IAbilitiesTargetTags> targetTags) { }

	public override bool IsNeedCombineEffect(AbilityType type) { }

	public override bool IsNeedDeliveryEffect(AbilityType type) { }

	public override bool IsNeedRetaliate(IBattleCard attackCard, IBattleCard targetCard) { }

	[AsyncStateMachine(typeof(<SecondDelay>d__17))]
	[NullableContext(0)]
	public UniTask<Boolean> SecondDelay() { }

}

