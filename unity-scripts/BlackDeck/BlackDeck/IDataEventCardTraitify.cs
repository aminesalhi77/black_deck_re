using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardTraitify : IDataEventBase, IEventBase
{
	string CardId { get; }

	List<ICardBase> Sacrifices { get; }

	List<IDeckCard> SacrificesCards { get; }
}
