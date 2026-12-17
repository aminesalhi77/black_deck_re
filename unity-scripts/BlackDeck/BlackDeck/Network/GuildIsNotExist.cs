namespace BlackDeck.Network;

public class GuildIsNotExist : NotFatalError
{
	public GuildIsNotExist(string description)
		: base(null)
	{
	}
}
