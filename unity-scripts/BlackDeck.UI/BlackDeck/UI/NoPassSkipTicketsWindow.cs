using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class NoPassSkipTicketsWindow : BaseWindow
{
	private const string Localization = "Windows.AutoGrinding.Info.";

	[Space]
	[SerializeField]
	private TextMeshProUGUI textBody;

	[Space]
	[SerializeField]
	private GameObject vipIcon;

	[SerializeField]
	private GameObject shopButton;

	[SerializeField]
	private DownloadImage subscriptionImage;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	public void OnShopButtonClick()
	{
	}

	public override void ResetElement()
	{
	}
}
