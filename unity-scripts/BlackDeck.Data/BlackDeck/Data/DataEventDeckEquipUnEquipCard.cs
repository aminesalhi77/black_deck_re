using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventDeckEquipUnEquipCard : IDataEventDeckEquipUnEquipCard, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDataModelCard> Cards { get; }
}
