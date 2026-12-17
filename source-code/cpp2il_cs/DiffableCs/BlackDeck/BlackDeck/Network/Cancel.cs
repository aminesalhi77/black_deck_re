namespace BlackDeck.Network;

public class Cancel : NetworkError
{

	[NullableContext(1)]
	public Cancel(string message, string description) { }

}

