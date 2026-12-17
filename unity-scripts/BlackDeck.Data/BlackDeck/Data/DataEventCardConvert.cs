using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventCardConvert : IDataEventCardConvert, IDataEventBase, IEventBase
{
	public IResourceItem ResourceItem { get; }

	public List<ICardBase> SacrificesCards { get; }

	public DataEventCardConvert(IResourceItem resourceItem, List<ICardBase> sacrificesCards)
	{
	}
}
