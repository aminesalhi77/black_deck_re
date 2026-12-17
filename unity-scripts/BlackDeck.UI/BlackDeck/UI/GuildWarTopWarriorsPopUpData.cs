using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarTopWarriorsPopUpData : GuildWarWindowData
{
	public IEnumerable<NetworkGuildWarChampion> ChampionsAttack;

	public IEnumerable<NetworkGuildWarChampion> ChampionsDefend;
}
