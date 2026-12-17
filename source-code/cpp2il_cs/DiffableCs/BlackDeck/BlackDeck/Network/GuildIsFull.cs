namespace BlackDeck.Network;

public class GuildIsFull : NotFatalError
{

	[NullableContext(1)]
	public GuildIsFull(string description) { }

}

