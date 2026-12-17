namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGuildBossChestClaim : BaseRequest<DataRequestGuildBossChestClaim, DataResultGuildBossChestClaim>
{
	public GuildBossType BossType; //Field offset: 0x48
	public GuildBossDifficulty BossDifficulty; //Field offset: 0x4C
	public string BossName; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildBossChestClaim() { }

	public DataRequestGuildBossChestClaim(GuildBossType bossType, GuildBossDifficulty bossDifficulty, string bossName) { }

}

