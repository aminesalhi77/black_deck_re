namespace BlackDeck.Network;

public class WrongBundle : NetworkError
{

	[NullableContext(1)]
	public WrongBundle(string description) { }

}

