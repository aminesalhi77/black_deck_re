using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class UpgradeSlotPopUp : BaseWindow
{
	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text speedText;

	[SerializeField]
	private TMP_Text upgradePriceText;

	[SerializeField]
	private string statFormat;

	private IFeatureSparringPit _featureSparringPit;

	private int _slotIndex;

	private const ConfigEnums.ResourceType ResType = ConfigEnums.ResourceType.Gem;

	private UniTask _upgradeSlot;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup(int slotIndex)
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

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	private void UpdateInfo()
	{
	}

	private void UpdatePrice()
	{
	}
}
