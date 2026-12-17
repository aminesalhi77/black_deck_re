using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestGuildBossStartBattle : BaseRequest<DataRequestGuildBossStartBattle, DataResultGuildBossStartBattle>
{
	public List<string> CardIds;
}
