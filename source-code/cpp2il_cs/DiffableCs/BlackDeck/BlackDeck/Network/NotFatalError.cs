namespace BlackDeck.Network;

public class NotFatalError : NetworkError
{

	[NullableContext(1)]
	public NotFatalError(string description) { }

}

