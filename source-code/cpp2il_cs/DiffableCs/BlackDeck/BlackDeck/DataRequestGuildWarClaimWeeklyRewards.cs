namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildWarClaimWeeklyRewards : BaseRequest<DataRequestGuildWarClaimWeeklyRewards, DataResultGuildWarClaimWeeklyRewards>
{
	public int Week; //Field offset: 0x48
	public int Year; //Field offset: 0x4C
	public GuildWarLeague League; //Field offset: 0x50
	public int Position; //Field offset: 0x54

	[JsonConstructor]
	public DataRequestGuildWarClaimWeeklyRewards() { }

	public DataRequestGuildWarClaimWeeklyRewards(int week, int year, GuildWarLeague league, int position) { }

}

