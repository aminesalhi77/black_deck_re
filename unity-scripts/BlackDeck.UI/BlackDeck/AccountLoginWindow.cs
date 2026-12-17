using BlackDeck.UI;
using TMPro;
using UnityEngine;

namespace BlackDeck;

public class AccountLoginWindow : BaseWindowWithData<AccountLoginWindowData>
{
	[Header("Controller")]
	[SerializeField]
	private GameObject[] buttonsProviders;

	[SerializeField]
	private TextMeshProUGUI[] textsButtonsProviders;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	public override void SetOrderCanvases(int order)
	{
	}

	public void OnButtonClick(int index)
	{
	}

	public void OnButtonClickCancel()
	{
	}
}
