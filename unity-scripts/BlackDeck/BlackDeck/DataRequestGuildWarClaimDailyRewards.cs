using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarClaimDailyRewards : BaseRequest<DataRequestGuildWarClaimDailyRewards, DataResultGuildWarClaimDailyRewards>
{
	public NetworkGuildInfo GuildInfo;

	public NetworkGuildWars GuildWars;

	[JsonConstructor]
	public DataRequestGuildWarClaimDailyRewards()
	{
	}

	public DataRequestGuildWarClaimDailyRewards(NetworkGuildInfo guildInfo, NetworkGuildWars guildWars)
	{
	}
}
