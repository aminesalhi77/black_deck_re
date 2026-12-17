namespace BlackDeck.Editor.Login;

public class AccountCollection
{
	[Nullable(1)]
	public Dictionary<String, AccountData> Accounts; //Field offset: 0x10

	public AccountCollection() { }

}

