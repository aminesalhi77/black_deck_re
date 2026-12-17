namespace BlackDeck.Network;

public class GuildIsFull : NotFatalError
{
	public GuildIsFull(string description)
		: base(null)
	{
	}
}
