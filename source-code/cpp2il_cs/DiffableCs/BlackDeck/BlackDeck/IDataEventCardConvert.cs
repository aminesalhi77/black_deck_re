namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardConvert : IDataEventBase, IEventBase
{

	public IResourceItem ResourceItem
	{
		 get { } //Length: 0
	}

	public List<ICardBase> SacrificesCards
	{
		 get { } //Length: 0
	}

	public IResourceItem get_ResourceItem() { }

	public List<ICardBase> get_SacrificesCards() { }

}

