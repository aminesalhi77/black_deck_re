using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarWeeklyResultData : WindowData
{
	public IReadOnlyList<IDataModelItem> Items;

	public NetworkGuildWarMetadataLeaderboard Leaderboard;

	public int IsoYear;
}
