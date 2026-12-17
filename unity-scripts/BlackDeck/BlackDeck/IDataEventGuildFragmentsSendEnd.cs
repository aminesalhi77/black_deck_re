using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventGuildFragmentsSendEnd : IDataEventBase, IEventBase
{
	string HelpId { get; }

	IReadOnlyList<IDataModelItem> Loot { get; }
}
