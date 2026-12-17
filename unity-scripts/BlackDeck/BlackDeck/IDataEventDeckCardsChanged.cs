using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventDeckCardsChanged : IDataEventBase, IEventBase
{
	IReadOnlyList<IDataModelCard> Cards { get; set; }
}
