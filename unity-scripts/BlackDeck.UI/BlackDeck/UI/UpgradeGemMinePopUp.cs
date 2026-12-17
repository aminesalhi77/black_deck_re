using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class UpgradeGemMinePopUp : BaseWindow
{
	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text speedText;

	[SerializeField]
	private TMP_Text capacityText;

	[SerializeField]
	private TMP_Text buttonText;

	[SerializeField]
	private string statFormat;

	private IFeatureGemMine _featureGemMine;

	private const ConfigEnums.ResourceType ResType = ConfigEnums.ResourceType.Gem;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	public void OnUpgradeTap()
	{
	}

	private void UpdateInfo()
	{
	}

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	private void UpdatePrice()
	{
	}
}
