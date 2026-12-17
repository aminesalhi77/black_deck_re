using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarChampionsPopUpData : WindowData
{
	public bool IsPlanningState;

	public NetworkGuildInfo GuildInfo;

	public int GuildWarPoints;

	public string WarId;

	public string GuildId;

	public IEnumerable<NetworkGuildWarChampion> Champions;

	public bool SelectChampionsAction;
}
