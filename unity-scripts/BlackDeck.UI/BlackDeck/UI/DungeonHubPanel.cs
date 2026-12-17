using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DungeonHubPanel : PoolElement
{
	[SerializeField]
	private DownloadImage bgImage;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private DownloadImage energyIcon;

	[SerializeField]
	private TMP_Text energyText;

	[SerializeField]
	private GameObject energyState;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private GameObject alertState;

	[SerializeField]
	private AlertPanel alertPanel;

	[SerializeField]
	private RectTransform lockIconRect;

	[SerializeField]
	private TimerBarUI timer;

	[SerializeField]
	private TimerBarUI timerDisabled;

	[SerializeField]
	private TutorialDungeonHubPanelItem tutorialItem;

	private ILocalization _localization;

	private IFeatureDungeons _featureDungeons;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureTimer _featureTimer;

	private IFeatureResources _featureResources;

	private IConfigDungeonChapter _dungeonChapter;

	private bool _isAll;

	private bool _isTimerState;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigDungeonChapter dungeonChapter, bool isAll)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	private void UpdateInfo()
	{
	}
}
