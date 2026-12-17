namespace BlackDeck.Network;

public class GuildHasPendingOperation : NotFatalError
{
	public GuildHasPendingOperation(string description)
		: base(null)
	{
	}
}
