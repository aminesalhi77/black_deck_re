namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGuildBossValidateDamages : BaseRequest<DataRequestGuildBossValidateDamages, DataResultGuildBossValidateDamages>
{
	public NetworkGuildBosses GuildBosses; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGuildBossValidateDamages() { }

	public DataRequestGuildBossValidateDamages(NetworkGuildBosses guildBosses) { }

}

