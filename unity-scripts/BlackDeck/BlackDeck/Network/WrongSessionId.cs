namespace BlackDeck.Network;

public class WrongSessionId : NetworkError
{
	public WrongSessionId(string description)
		: base(null, null)
	{
	}
}
