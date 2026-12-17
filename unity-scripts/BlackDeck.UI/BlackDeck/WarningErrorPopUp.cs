using BlackDeck.UI;
using TMPro;
using UnityEngine;

namespace BlackDeck;

public class WarningErrorPopUp : BaseWindowWithData<WarningErrorWindowData>
{
	[SerializeField]
	private StaticButton closeButton;

	[SerializeField]
	private GameObject closeButtonState;

	[SerializeField]
	private GameObject createNewAccountState;

	[SerializeField]
	private GameObject switchToProdState;

	[SerializeField]
	private TextMeshProUGUI labelText;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[SerializeField]
	private TextMeshProUGUI buttonText;

	[SerializeField]
	private TextMeshProUGUI createNewAccountButtonText;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	private bool IsLoading => false;

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	public void SendEmail()
	{
	}

	public void OnCreateNewAccount()
	{
	}

	public void OnSwitchToProdTap()
	{
	}
}
