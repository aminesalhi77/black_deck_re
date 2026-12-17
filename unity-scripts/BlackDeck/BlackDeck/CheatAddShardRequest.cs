using System.Collections.Generic;

namespace BlackDeck;

public class CheatAddShardRequest : BaseRequest<CheatAddShardRequest, CheatAddShardResult>
{
	public Dictionary<string, int> Count;
}
