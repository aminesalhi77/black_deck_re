namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildBossOpenDifficultyChanged : BaseRequest<DataRequestGuildBossOpenDifficultyChanged, DataResultGuildBossOpenDifficultyChanged>
{
	public GuildBossType BossType; //Field offset: 0x48
	public GuildBossDifficulty OpenDifficulty; //Field offset: 0x4C

	[JsonConstructor]
	public DataRequestGuildBossOpenDifficultyChanged() { }

	public DataRequestGuildBossOpenDifficultyChanged(GuildBossDifficulty openDifficulty, GuildBossType bossType) { }

}

