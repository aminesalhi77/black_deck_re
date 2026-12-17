using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class SummonCardResult : BaseResult
{
	public IReadOnlyList<SummonCardItem> SummonedItems { get; set; }

	public IReadOnlyDictionary<string, int> SummonIndexHistory { get; set; }
}
