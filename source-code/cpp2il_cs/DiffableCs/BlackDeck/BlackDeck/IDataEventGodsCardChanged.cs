namespace BlackDeck;

public interface IDataEventGodsCardChanged : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IDataModelCard Card
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IDataModelCard get_Card() { }

}

