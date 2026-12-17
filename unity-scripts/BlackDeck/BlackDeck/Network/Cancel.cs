namespace BlackDeck.Network;

public class Cancel : NetworkError
{
	public Cancel(string message, string description)
		: base(null, null)
	{
	}
}
