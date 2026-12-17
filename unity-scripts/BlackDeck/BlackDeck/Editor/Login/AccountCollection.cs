using System;
using System.Collections.Generic;

namespace BlackDeck.Editor.Login;

[Serializable]
public class AccountCollection
{
	public Dictionary<string, AccountData> Accounts;
}
