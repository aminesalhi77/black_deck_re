using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventGuildFragmentsSendEnd : IDataEventGuildFragmentsSendEnd, IDataEventBase, IEventBase
{
	public string HelpId { get; }

	public IReadOnlyList<IDataModelItem> Loot { get; }

	public DataEventGuildFragmentsSendEnd(string helpId, IReadOnlyList<IDataModelItem> loot)
	{
	}
}
