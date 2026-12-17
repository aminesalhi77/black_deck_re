using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardEvolve : IDataEventBase, IEventBase
{
	IDeckCard Card { get; }

	IDeckCard OldCard { get; }

	List<ICardBase> Sacrifices { get; }

	List<IDeckCard> SacrificesCards { get; }
}
