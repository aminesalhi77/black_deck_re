using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataEventDeckCardsChanged : IDataEventDeckCardsChanged, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDataModelCard> Cards { get; set; }

	public DataEventDeckCardsChanged(IReadOnlyList<IDataModelCard> cards)
	{
	}
}
