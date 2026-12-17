namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildBossFinishBattle : BaseRequest<DataRequestGuildBossFinishBattle, DataResultGuildBossFinishBattle>
{
	public GuildBossType BossType; //Field offset: 0x48
	public GuildBossDifficulty BossDifficulty; //Field offset: 0x4C
	public IReadOnlyDictionary<String, Int32> AllyCardsCausedDamage; //Field offset: 0x50
	public long UserDamage; //Field offset: 0x58
	public bool IsWin; //Field offset: 0x60

	public DataRequestGuildBossFinishBattle() { }

}

