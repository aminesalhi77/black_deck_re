using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardLevelUp : IDataEventBase, IEventBase
{
	string CardId { get; }

	IDataModelCard OldCard { get; }

	List<ICardBase> Sacrifices { get; }

	List<IDeckCard> SacrificesCards { get; }

	string Source { get; }
}
