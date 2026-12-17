namespace BlackDeck.Network;

public class GuildWarNotFound : NotFatalError
{

	[NullableContext(1)]
	public GuildWarNotFound(string description) { }

}

