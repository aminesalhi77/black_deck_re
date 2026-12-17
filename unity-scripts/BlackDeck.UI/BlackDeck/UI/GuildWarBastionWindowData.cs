using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarBastionWindowData : WindowData
{
	public ConfigEnums.GuildWarPosition Position;

	public string WarId;

	public IReadOnlyList<IGuildWarBastionInfo> BastionInfos;
}
