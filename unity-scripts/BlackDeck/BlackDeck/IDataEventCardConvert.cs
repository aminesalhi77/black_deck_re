using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardConvert : IDataEventBase, IEventBase
{
	IResourceItem ResourceItem { get; }

	List<ICardBase> SacrificesCards { get; }
}
