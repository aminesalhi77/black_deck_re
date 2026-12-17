namespace BlackDeck.Network;

public class UserHasNoGuild : NotFatalError
{
	public UserHasNoGuild(string description)
		: base(null)
	{
	}
}
