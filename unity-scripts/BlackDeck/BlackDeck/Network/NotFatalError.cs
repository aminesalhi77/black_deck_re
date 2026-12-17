namespace BlackDeck.Network;

public class NotFatalError : NetworkError
{
	public NotFatalError(string description)
		: base(null, null)
	{
	}
}
