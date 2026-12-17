namespace BlackDeck.Network;

public class AccountBanned : NetworkError
{

	[NullableContext(1)]
	public AccountBanned(string description) { }

}

