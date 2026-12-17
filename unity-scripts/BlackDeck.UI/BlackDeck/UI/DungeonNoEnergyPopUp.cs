using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DungeonNoEnergyPopUp : BaseWindowWithData<DungeonNoEnergyWindowData>
{
	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private TimerBarUI timer;

	[SerializeField]
	private DownloadImage energyImage;

	private ILocalization _localization;

	private IFeatureTimer _featureTimer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
