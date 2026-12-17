namespace BlackDeck.Data;

public sealed class DataEventGuildBossDifficultyUnlocked : IDataEventGuildBossDifficultyUnlocked, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly GuildBossType <BossType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly GuildBossDifficulty <BossDifficulty>k__BackingField; //Field offset: 0x14

	public override GuildBossDifficulty BossDifficulty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override GuildBossType BossType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildBossDifficultyUnlocked(GuildBossType bossType, GuildBossDifficulty bossDifficulty) { }

	[CompilerGenerated]
	public override GuildBossDifficulty get_BossDifficulty() { }

	[CompilerGenerated]
	public override GuildBossType get_BossType() { }

}

