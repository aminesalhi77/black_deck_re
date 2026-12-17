using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsSeasonPanel : LiveOpsBasePanel
{
	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private RectTransform header;

	[SerializeField]
	private float headerLockOffset;

	[Space]
	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private SeasonCardsPanel seasonCardsPanel;

	[SerializeField]
	private Transform seasonParticlesParent;

	[SerializeField]
	private Image seasonBackLightImage;

	[SerializeField]
	private TMP_Text seasonTitleText;

	[SerializeField]
	private TMP_Text seasonOrderText;

	[Space]
	[SerializeField]
	private TrophyRoadLevelBar trophyRoadLevelBar;

	[SerializeField]
	private Image trophyRoadPanelImage;

	[SerializeField]
	private Image trophyRoadPatternImage;

	[SerializeField]
	private Image trophyRoadLightImage;

	[SerializeField]
	private ParticleSystem trophyRoadParticles;

	[SerializeField]
	private Alert trophyRoadAlert;

	[Space]
	[SerializeField]
	private GameObject battlePassButtonState;

	[SerializeField]
	private DownloadImage battlePassButtonImage;

	[Space]
	[SerializeField]
	private GameObject summonButtonState;

	[SerializeField]
	private DownloadImage summonButtonImage;

	[SerializeField]
	private Alert summonAlert;

	private Vector2 _headerAnchoredPosition;

	private (RemoteParticles? target, RemoteParticles? fallback) _seasonParticles;

	private IAssets _assets;

	private ILocalization _localization;

	private IConfigLiveOpsEvent? _seasonEventConfig;

	private IConfigLiveOpsEvent? _battlePassEventConfig;

	private IConfigLiveOpsEvent? _summonEventConfig;

	private IConfigLiveOpsEvent? _trophyRoadConfig;

	private IFeatureTrophyRoad _featureTrophyRoad;

	private IFeatureSeason _featureSeason;

	private IFeatureTimer _featureTimer;

	private const string titleLocalizationKey = "Windows.Event.{0}.Title";

	private const string orderLocalizationKey = "Windows.Event.{0}.OrderedText";

	public void OnTrophyRoadButtonClicked()
	{
	}

	public void OnInfoButtonClicked()
	{
	}

	public void OnBattlePassButtonClicked()
	{
	}

	public void OnSeasonSummonButtonClicked()
	{
	}

	public override void OnCreate()
	{
	}

	public override bool CanBeClosed()
	{
		return false;
	}

	private bool IsSeasonEventsWithNoPanelAvailable()
	{
		return false;
	}

	private bool IsSeasonUnlockedAndActive()
	{
		return false;
	}

	public override void SetupEvents(IConfigLiveOpsGroup eventGroup)
	{
	}

	public override void UpdateEvent(string id)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupBattlePass(string id, LiveOpsStatus status)
	{
	}

	private void SetupSummon(string id, LiveOpsStatus status)
	{
	}

	private void SetupTrophyRoad(string id, LiveOpsStatus status)
	{
	}

	private void SetupSeason(string id, LiveOpsStatus status)
	{
	}

	private void Update()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void SetupTrophyRoadGraphic(IConfigTrophyRoad config)
	{
	}

	private void SetupSeasonGraphic(IConfigSeason config)
	{
	}
}
