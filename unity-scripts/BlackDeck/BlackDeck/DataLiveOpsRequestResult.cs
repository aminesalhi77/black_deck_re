using System.Collections.Generic;

namespace BlackDeck;

public class DataLiveOpsRequestResult : BaseResult
{
	public Dictionary<string, int> Groups;

	public Dictionary<string, List<ILiveOpsEntity>> EntriesByEventId;
}
