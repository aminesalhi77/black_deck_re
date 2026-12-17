using System.Collections.Generic;

namespace BlackDeck;

public sealed class DungeonsStartBattleResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Loot;
}
