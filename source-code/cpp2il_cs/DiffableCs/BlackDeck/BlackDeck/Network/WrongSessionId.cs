namespace BlackDeck.Network;

public class WrongSessionId : NetworkError
{

	[NullableContext(1)]
	public WrongSessionId(string description) { }

}

