namespace BlackDeck.Network;

public class UserAlreadyInGuild : NotFatalError
{

	[NullableContext(1)]
	public UserAlreadyInGuild(string description) { }

}

