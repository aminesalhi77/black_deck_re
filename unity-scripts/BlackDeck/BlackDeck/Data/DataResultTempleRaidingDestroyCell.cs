using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataResultTempleRaidingDestroyCell : BaseResult
{
	public IReadOnlyList<IDataModelItem>? Loot { get; set; }
}
