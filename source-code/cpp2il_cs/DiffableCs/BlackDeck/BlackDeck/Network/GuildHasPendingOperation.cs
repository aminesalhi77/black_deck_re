namespace BlackDeck.Network;

public class GuildHasPendingOperation : NotFatalError
{

	[NullableContext(1)]
	public GuildHasPendingOperation(string description) { }

}

