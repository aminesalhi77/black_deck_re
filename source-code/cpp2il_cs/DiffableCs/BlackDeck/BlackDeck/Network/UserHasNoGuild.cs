namespace BlackDeck.Network;

public class UserHasNoGuild : NotFatalError
{

	[NullableContext(1)]
	public UserHasNoGuild(string description) { }

}

