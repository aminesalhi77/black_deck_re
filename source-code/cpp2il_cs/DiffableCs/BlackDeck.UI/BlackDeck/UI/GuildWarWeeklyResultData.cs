namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarWeeklyResultData : WindowData
{
	public IReadOnlyList<IDataModelItem> Items; //Field offset: 0x10
	public NetworkGuildWarMetadataLeaderboard Leaderboard; //Field offset: 0x18
	public int IsoYear; //Field offset: 0x20

	public GuildWarWeeklyResultData() { }

}

