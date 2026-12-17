using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataResultGodsSummon : BaseResult
{
	public IReadOnlyList<ISummonItem> SummonedItems;
}
