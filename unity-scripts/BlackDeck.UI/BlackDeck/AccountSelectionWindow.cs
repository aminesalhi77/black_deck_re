using System;
using System.Collections.Generic;
using BlackDeck.UI;
using TMPro;
using UnityEngine;

namespace BlackDeck;

public class AccountSelectionWindow : BaseWindowWithData<AccountSelectionWindowData>
{
	private const string Localization = "PopUps.Account.Selection.";

	[Space]
	[SerializeField]
	private TextMeshProUGUI textLabel;

	[Space]
	[SerializeField]
	private Transform topContent;

	[SerializeField]
	private Transform botContent;

	private readonly List<AccountUserPanel> userPanels;

	private Action<AccountUserPanelData> _onCancelButtonClick;

	private Action<AccountUserPanelData, AccountUserPanelData> _onConfirmButtonClick;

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

	private void OnPanelClick()
	{
	}

	public void OnCancelButtonClick()
	{
	}

	public void OnConfirmButtonClick()
	{
	}
}
