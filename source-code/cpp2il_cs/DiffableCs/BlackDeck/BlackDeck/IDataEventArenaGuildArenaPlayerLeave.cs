namespace BlackDeck;

public interface IDataEventArenaGuildArenaPlayerLeave : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string PlayerId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_PlayerId() { }

}

