using System.Collections.Generic;

namespace BlackDeck;

public interface IDataFuseEvent : IDataEventBase, IEventBase
{
	IReadOnlyList<IDeckCard> FusedCards { get; }

	string FuseId { get; }
}
