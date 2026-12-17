using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataEventSummon : IDataEventSummon, IDataEventBase, IEventBase
{
	public IReadOnlyList<ISummonItem> SummonedItems { get; }

	public DataEventSummon(IReadOnlyList<ISummonItem> summonedItems)
	{
	}
}
