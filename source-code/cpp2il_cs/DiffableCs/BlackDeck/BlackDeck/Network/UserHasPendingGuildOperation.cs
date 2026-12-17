namespace BlackDeck.Network;

public class UserHasPendingGuildOperation : NotFatalError
{

	[NullableContext(1)]
	public UserHasPendingGuildOperation(string description) { }

}

