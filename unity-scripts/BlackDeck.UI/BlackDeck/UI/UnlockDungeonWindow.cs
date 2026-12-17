using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class UnlockDungeonWindow : BaseWindowWithData<UnlockDungeonWindowData>
{
	private const string Localization = "PopUps.UnlockDungeon.";

	[SerializeField]
	[Space]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text confirmText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private TMP_Text waitOrBuyText;

	[SerializeField]
	private TMP_Text timerText;

	[SerializeField]
	private DownloadImage dungeonImage;

	[SerializeField]
	private TMP_Text unlockButtonText;

	private UniTask _unlockDungeon;

	private string dungeonId;

	private IFeatureTimer _featureTimer;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void Setup(string dungeonId)
	{
	}

	private void UpdateTimer()
	{
	}

	private void UpdateUnlockButton()
	{
	}

	public void OnUnlockButtonClick()
	{
	}

	private bool CheckPrice(int priceGems)
	{
		return false;
	}
}
