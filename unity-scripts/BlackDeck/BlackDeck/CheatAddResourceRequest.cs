using System.Collections.Generic;

namespace BlackDeck;

public class CheatAddResourceRequest : BaseRequest<CheatAddResourceRequest, CheatAddResourceResult>
{
	public Dictionary<ConfigEnums.ResourceType, int> Items;

	public string ActiveBattlePassEventId;
}
