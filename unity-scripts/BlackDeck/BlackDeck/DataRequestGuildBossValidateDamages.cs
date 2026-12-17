using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGuildBossValidateDamages : BaseRequest<DataRequestGuildBossValidateDamages, DataResultGuildBossValidateDamages>
{
	public NetworkGuildBosses GuildBosses;

	[JsonConstructor]
	public DataRequestGuildBossValidateDamages()
	{
	}

	public DataRequestGuildBossValidateDamages(NetworkGuildBosses guildBosses)
	{
	}
}
