using System;

namespace BlackDeck.UI;

public class AccountAlertWindowData : WindowData
{
	public AccountUserPanelData UserPanelData { get; }

	public Action OnConfirmButtonClick { get; }

	public Action OnCancelButtonClick { get; }

	public AccountAlertWindowData(AccountUserPanelData userPanelData, Action onConfirmButtonClick, Action onCancelButtonClick = null)
	{
	}
}
