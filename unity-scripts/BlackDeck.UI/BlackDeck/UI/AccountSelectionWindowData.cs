using System;
using System.Collections.Generic;

namespace BlackDeck.UI;

public class AccountSelectionWindowData : WindowData
{
	public string LocalizationLabelKey { get; }

	public List<AccountUserPanelData> UserPanelsData { get; }

	public Action<AccountUserPanelData, AccountUserPanelData> OnConfirmButtonClick { get; }

	public Action<AccountUserPanelData> OnCancelButtonClick { get; }

	public AccountSelectionWindowData(string localizationLabelKey, List<AccountUserPanelData> userPanelsData, Action<AccountUserPanelData, AccountUserPanelData> onConfirmButtonClick, Action<AccountUserPanelData> onCancelButtonClick = null)
	{
	}
}
