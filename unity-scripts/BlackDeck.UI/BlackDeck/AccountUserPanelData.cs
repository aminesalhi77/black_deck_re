using System;

namespace BlackDeck;

public class AccountUserPanelData
{
	public readonly (IAuthProvider provider, NetworkContext context) Data;

	public Action OnButtonClick { get; set; }

	public AccountUserPanelData((IAuthProvider provider, NetworkContext context) data)
	{
	}
}
