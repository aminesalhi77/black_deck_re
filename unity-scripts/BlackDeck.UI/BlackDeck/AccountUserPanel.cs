using System;
using BlackDeck.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public class AccountUserPanel : PoolElement
{
	private const string Localization = "PopUps.Account.Selection.";

	[SerializeField]
	private DownloadImage accountTypeIcon;

	[SerializeField]
	private DownloadImage userIcon;

	[SerializeField]
	private Image border;

	[Space]
	[SerializeField]
	private TextMeshProUGUI rankText;

	[SerializeField]
	private TextMeshProUGUI usernameText;

	[SerializeField]
	private TextMeshProUGUI addInfoText;

	[SerializeField]
	private TextMeshProUGUI lastLoginText;

	[SerializeField]
	[Space]
	private Toggle toggleObj;

	private Action _onButtonClick;

	public AccountUserPanelData Data { get; private set; }

	public bool Selected => false;

	public void Setup(AccountUserPanelData data)
	{
	}

	public void SetState(bool state)
	{
	}

	public void OnButtonClick()
	{
	}

	public override void ResetElement()
	{
	}
}
