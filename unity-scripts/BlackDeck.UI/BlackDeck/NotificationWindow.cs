using System;
using System.Runtime.CompilerServices;
using BlackDeck.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public sealed class NotificationWindow : BaseWindowWithData<NotificationWindowData>, ISubWindow
{
	[CompilerGenerated]
	private static Func<bool> m_OnClickNotificationWindow;

	[SerializeField]
	[Space]
	private GameObject missionCompletePanel;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TextMeshProUGUI label;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	[Space]
	private TextMeshProUGUI eventScoreText;

	[SerializeField]
	private TextMeshProUGUI eventLootText;

	[SerializeField]
	[Space]
	private GameObject iconQuest;

	[SerializeField]
	private GameObject iconOther;

	[Space]
	[SerializeField]
	private GameObject descriptionMissionState;

	[SerializeField]
	private GameObject descriptionEventScoreState;

	[SerializeField]
	private GameObject descriptionEventLootState;

	[SerializeField]
	[Space]
	private CanvasGroup acceptIcon;

	[SerializeField]
	private GameObject splashIcon;

	[SerializeField]
	[Space]
	private DefaultButton button;

	[SerializeField]
	[Header("Fragments Received Panel")]
	private GameObject fragmentsReceivedPanel;

	[SerializeField]
	private DownloadImage fragmentCardImage;

	[SerializeField]
	private Image fragmentBorderImage;

	[SerializeField]
	private TMP_Text fragmentsCount;

	[SerializeField]
	private TMP_Text fragmentUserInfoText;

	private IConfig _config;

	private ILocalization _localization;

	private IConfigSoftCurrency _configSoftCurrency;

	private IFeatureLiveOps _featureLiveOps;

	private IDataModelMission _missionData;

	private IConfigLiveOpsEvent _eventConfig;

	private Sequence _moveTween;

	private readonly string _cardSpriteFormat;

	private const float Y_OFFSET = 175f;

	private readonly string _guildsLocalizeKey;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public static event Func<bool> OnClickNotificationWindow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	private void SetupMissionCompletePanel()
	{
	}

	private void SetupDefaultMissionPanel()
	{
	}

	private void SetupEventMissionPanel()
	{
	}

	private void SetupFragmentsReceivedPanel()
	{
	}

	private void ShowNotification()
	{
	}

	public void OnClick()
	{
	}

	public override void SetOrderCanvases(int order)
	{
	}

	public override void EnableCanvases()
	{
	}

	public override void DisableCanvases()
	{
	}

	protected override void ResetWindow()
	{
	}
}
