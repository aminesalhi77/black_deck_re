namespace BlackDeck.Network;

public class GuildBattleAlreadyStarted : NotFatalError
{

	[NullableContext(1)]
	public GuildBattleAlreadyStarted(string description) { }

}

