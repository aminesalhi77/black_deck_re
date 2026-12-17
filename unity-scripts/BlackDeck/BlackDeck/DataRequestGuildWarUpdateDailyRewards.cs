using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarUpdateDailyRewards : BaseRequest<DataRequestGuildWarUpdateDailyRewards, DataResultGuildWarUpdateDailyRewards>
{
	public IReadOnlyList<NetworkGuildWarInfo> WarInfos;

	public string GuildId;

	[JsonConstructor]
	public DataRequestGuildWarUpdateDailyRewards()
	{
	}

	public DataRequestGuildWarUpdateDailyRewards(IReadOnlyList<NetworkGuildWarInfo> warInfos, string guildId)
	{
	}
}
