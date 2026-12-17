using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarGodStartBattle : BaseRequest<DataRequestGuildWarGodStartBattle, DataResultGuildWarGodStartBattle>
{
	public IReadOnlyList<string> CardIds;

	public string GuildShard;

	[JsonConstructor]
	public DataRequestGuildWarGodStartBattle()
	{
	}

	public DataRequestGuildWarGodStartBattle(IReadOnlyList<string> cardIds, string guildShard)
	{
	}
}
