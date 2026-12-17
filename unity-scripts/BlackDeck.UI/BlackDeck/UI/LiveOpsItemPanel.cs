using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsItemPanel : PoolElement
{
	[SerializeField]
	private DownloadImage bannerImage;

	[Space]
	[SerializeField]
	private TMP_Text labelBigText;

	[SerializeField]
	private TMP_Text labelSmallText;

	[SerializeField]
	private TMP_Text stageCounter;

	[Space]
	[SerializeField]
	private TimerBarUI timerBar;

	[Space]
	[SerializeField]
	private GameObject newAlert;

	[Space]
	[SerializeField]
	private GameObject alertPanel;

	[SerializeField]
	private TMP_Text alertPanelCount;

	[Space]
	[SerializeField]
	private GameObject tournamentIcon;

	[SerializeField]
	private GameObject godsIcon;

	[SerializeField]
	private RectTransform lockPanel;

	[SerializeField]
	private CanvasGroup finishedPanelCanvasGroup;

	[SerializeField]
	private Image blockPanel;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureTimer _featureTimer;

	private IFeatureCampaign _featureCampaign;

	private const string LocalizeKey = "Windows.Event.";

	private LiveOpsStatus _status;

	private LiveOpsLockStatus _lockStatus;

	private IConfigLiveOpsEvent _eventConfig;

	public string ID { get; private set; }

	public void Setup(string key)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateEventStatus()
	{
	}

	private void UpdateTimer()
	{
	}

	public void OnClick()
	{
	}

	private void ShowLiveOpsLockInfo()
	{
	}

	private void UpdateStage()
	{
	}
}
