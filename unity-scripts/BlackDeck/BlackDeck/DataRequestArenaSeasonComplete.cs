using System;

namespace BlackDeck;

public sealed class DataRequestArenaSeasonComplete : BaseRequest<DataRequestArenaSeasonComplete, DataResultArenaSeasonComplete>
{
	public DateTime SeasonStart;

	public DateTime SeasonEnd;
}
