namespace BlackDeck;

public interface IDataEventGodsCardUpgraded : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string CardId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public GodsCardUpdateType GodsCardUpdateType
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_CardId() { }

	public GodsCardUpdateType get_GodsCardUpdateType() { }

}

