namespace BlackDeck.Network;

public class GuildMessageNotFound : NotFatalError
{
	public GuildMessageNotFound(string description)
		: base(null)
	{
	}
}
