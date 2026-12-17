using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarStartBattle : BaseRequest<DataRequestGuildWarStartBattle, DataResultGuildWarStartBattle>
{
	public IReadOnlyList<string> CardIds;

	public string GuildShard;

	[JsonConstructor]
	public DataRequestGuildWarStartBattle()
	{
	}

	public DataRequestGuildWarStartBattle(IReadOnlyList<string> cardIds, string guildShard)
	{
	}
}
