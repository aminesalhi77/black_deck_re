namespace BlackDeck.Network;

public class ServerUnresponsive : NetworkError
{

	[NullableContext(1)]
	public ServerUnresponsive(string description) { }

}

