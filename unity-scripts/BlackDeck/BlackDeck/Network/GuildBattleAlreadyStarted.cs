namespace BlackDeck.Network;

public class GuildBattleAlreadyStarted : NotFatalError
{
	public GuildBattleAlreadyStarted(string description)
		: base(null)
	{
	}
}
