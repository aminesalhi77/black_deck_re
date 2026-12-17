namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class LogAutoBattle : ILogAutoBattle
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCard, Int32> <>9__30_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBattleCard, Int32> <>9__30_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <.ctor>b__30_0(IBattleCard x) { }

		[NullableContext(0)]
		internal int <.ctor>b__30_1(IBattleCard x) { }

	}

	[CompilerGenerated]
	private readonly GameMode <GameMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <GuildBossDamage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly GuildBossDifficulty <GuildBossDifficulty>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <BattleResult>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <AllTurnNumber>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <StartPlayerDecPower>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <StartEnemyDecPower>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <EndPlayerDecPower>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly int <EndEnemyDecPower>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Dictionary<String, Object> <Log>k__BackingField; //Field offset: 0x40

	public override int AllTurnNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int BattleResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int EndEnemyDecPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int EndPlayerDecPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override long GuildBossDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override GuildBossDifficulty GuildBossDifficulty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Dictionary<String, Object> Log
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int StartEnemyDecPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int StartPlayerDecPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LogAutoBattle(GameMode gameMode, IBattleLogics battleLogics) { }

	[CompilerGenerated]
	public override int get_AllTurnNumber() { }

	[CompilerGenerated]
	public override int get_BattleResult() { }

	[CompilerGenerated]
	public override int get_EndEnemyDecPower() { }

	[CompilerGenerated]
	public override int get_EndPlayerDecPower() { }

	[CompilerGenerated]
	public override GameMode get_GameMode() { }

	[CompilerGenerated]
	public override long get_GuildBossDamage() { }

	[CompilerGenerated]
	public override GuildBossDifficulty get_GuildBossDifficulty() { }

	[CompilerGenerated]
	public override Dictionary<String, Object> get_Log() { }

	[CompilerGenerated]
	public override int get_StartEnemyDecPower() { }

	[CompilerGenerated]
	public override int get_StartPlayerDecPower() { }

	public override string GetAnalyticsLog() { }

}

