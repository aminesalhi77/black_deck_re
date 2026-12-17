namespace BlackDeck.Network;

public class AccountAlreadyLinked : NotFatalError
{

	[NullableContext(1)]
	public AccountAlreadyLinked(string description) { }

}

