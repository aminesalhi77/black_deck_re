using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildJoin : BaseRequest<DataRequestGuildJoin, DataResultGuildJoin>
{
	public string GuildId;

	public GuildRole GuildRole;

	public bool IsSelfJoin;

	public int GuildLevel;

	[JsonConstructor]
	public DataRequestGuildJoin()
	{
	}

	public DataRequestGuildJoin(string guildId, GuildRole guildRole, bool isSelfJoin, int guildLevel)
	{
	}
}
