namespace BlackDeck.Network;

public class UserHasPendingGuildOperation : NotFatalError
{
	public UserHasPendingGuildOperation(string description)
		: base(null)
	{
	}
}
