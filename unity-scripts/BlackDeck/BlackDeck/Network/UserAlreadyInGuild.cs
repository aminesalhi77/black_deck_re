namespace BlackDeck.Network;

public class UserAlreadyInGuild : NotFatalError
{
	public UserAlreadyInGuild(string description)
		: base(null)
	{
	}
}
