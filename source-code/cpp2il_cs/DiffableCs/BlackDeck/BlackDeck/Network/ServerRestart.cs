namespace BlackDeck.Network;

public class ServerRestart : NetworkError
{

	[NullableContext(1)]
	public ServerRestart(string description) { }

}

