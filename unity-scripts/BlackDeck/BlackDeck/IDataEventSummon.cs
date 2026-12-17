using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventSummon : IDataEventBase, IEventBase
{
	IReadOnlyList<ISummonItem> SummonedItems { get; }
}
