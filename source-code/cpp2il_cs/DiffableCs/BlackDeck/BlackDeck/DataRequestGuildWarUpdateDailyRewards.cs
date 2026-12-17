namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildWarUpdateDailyRewards : BaseRequest<DataRequestGuildWarUpdateDailyRewards, DataResultGuildWarUpdateDailyRewards>
{
	public IReadOnlyList<NetworkGuildWarInfo> WarInfos; //Field offset: 0x48
	public string GuildId; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildWarUpdateDailyRewards() { }

	public DataRequestGuildWarUpdateDailyRewards(IReadOnlyList<NetworkGuildWarInfo> warInfos, string guildId) { }

}

