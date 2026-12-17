namespace BlackDeck.Network;

public class HasNoGuild : NotFatalError
{

	[NullableContext(1)]
	public HasNoGuild(string description) { }

}

