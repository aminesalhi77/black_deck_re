using System;
using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class AccountLoginWindowData : WindowData
{
	public IReadOnlyList<IAuthProvider> Providers { get; }

	public IReadOnlyList<Action> OnLogin { get; }

	public Action OnCancel { get; }

	public AccountLoginWindowData(IReadOnlyList<IAuthProvider> providers, IReadOnlyList<Action> onLogin, Action onCancel)
	{
	}
}
