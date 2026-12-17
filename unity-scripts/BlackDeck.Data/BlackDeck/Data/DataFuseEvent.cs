using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataFuseEvent : IDataFuseEvent, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDeckCard> FusedCards { get; }

	public string FuseId { get; }

	public DataFuseEvent(List<IDeckCard> fusedCards, string fuseId)
	{
	}
}
