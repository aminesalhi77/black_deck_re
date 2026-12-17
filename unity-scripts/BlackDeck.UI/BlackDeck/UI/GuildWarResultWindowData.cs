using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarResultWindowData : WindowData
{
	public IReadOnlyList<IGuildWarDayliReward> Rewards { get; }

	public GuildWarResultWindowData(IReadOnlyList<IGuildWarDayliReward> rewards)
	{
	}
}
