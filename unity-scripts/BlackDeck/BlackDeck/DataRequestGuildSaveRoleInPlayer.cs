using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGuildSaveRoleInPlayer : BaseRequest<DataRequestGuildSaveRoleInPlayer, DataResultGuildSaveRoleInPlayer>
{
	public GuildRole Role;

	[JsonConstructor]
	public DataRequestGuildSaveRoleInPlayer()
	{
	}

	public DataRequestGuildSaveRoleInPlayer(GuildRole role)
	{
	}
}
