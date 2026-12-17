using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataResultTempleRaidingInitState : BaseResult
{
	public IReadOnlyList<IDataModelItem>? Loot { get; set; }
}
