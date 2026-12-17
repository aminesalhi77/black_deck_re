namespace BlackDeck.Network;

public class GuildIsNotExist : NotFatalError
{

	[NullableContext(1)]
	public GuildIsNotExist(string description) { }

}

