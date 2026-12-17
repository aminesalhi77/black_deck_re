using System;
using BlackDeck.UI;
using UnityEngine;

namespace BlackDeck;

public class AccountAlertWindow : BaseWindowWithData<AccountAlertWindowData>
{
	private const string Localization = "PopUps.Account.Alert.";

	[SerializeField]
	private AccountUserPanel userPanel;

	private Action _onCancelButtonClick;

	private Action _onConfirmButtonClick;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void SetOrderCanvases(int order)
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnCancelButtonClick()
	{
	}

	public void OnConfirmButtonClick()
	{
	}
}
