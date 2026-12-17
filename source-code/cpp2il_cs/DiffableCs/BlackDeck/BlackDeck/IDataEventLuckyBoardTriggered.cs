namespace BlackDeck;

public interface IDataEventLuckyBoardTriggered : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string PackId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_PackId() { }

}

