using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatAddLootResult : BaseResult
{
	public List<IDataModelItem> Reward { get; set; }
}
