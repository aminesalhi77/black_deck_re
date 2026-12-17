namespace BlackDeck.Network;

public class BadInternet : NetworkError
{

	[NullableContext(1)]
	public BadInternet(string description) { }

}

