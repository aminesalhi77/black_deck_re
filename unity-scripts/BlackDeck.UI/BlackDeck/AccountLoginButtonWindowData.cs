using System;
using BlackDeck.UI;

namespace BlackDeck;

public class AccountLoginButtonWindowData : WindowData
{
	public readonly Action OnLogin;

	public AccountLoginButtonWindowData(Action onLogin)
	{
	}
}
