namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildWarClaimDailyRewards : BaseRequest<DataRequestGuildWarClaimDailyRewards, DataResultGuildWarClaimDailyRewards>
{
	public NetworkGuildInfo GuildInfo; //Field offset: 0x48
	public NetworkGuildWars GuildWars; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildWarClaimDailyRewards() { }

	public DataRequestGuildWarClaimDailyRewards(NetworkGuildInfo guildInfo, NetworkGuildWars guildWars) { }

}

