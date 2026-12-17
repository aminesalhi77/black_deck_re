using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarClaimWeeklyRewards : BaseRequest<DataRequestGuildWarClaimWeeklyRewards, DataResultGuildWarClaimWeeklyRewards>
{
	public int Week;

	public int Year;

	public ConfigEnums.GuildWarLeague League;

	public int Position;

	[JsonConstructor]
	public DataRequestGuildWarClaimWeeklyRewards()
	{
	}

	public DataRequestGuildWarClaimWeeklyRewards(int week, int year, ConfigEnums.GuildWarLeague league, int position)
	{
	}
}
