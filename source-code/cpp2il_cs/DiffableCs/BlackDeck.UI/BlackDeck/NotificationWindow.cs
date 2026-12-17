namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class NotificationWindow : BaseWindowWithData<NotificationWindowData>, ISubWindow
{
	[CompilerGenerated]
	private static Func<Boolean> OnClickNotificationWindow; //Field offset: 0x0
	private const float Y_OFFSET = 175; //Field offset: 0x0
	[SerializeField]
	[Space]
	private GameObject missionCompletePanel; //Field offset: 0x120
	[SerializeField]
	private RectTransform root; //Field offset: 0x128
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x130
	[SerializeField]
	private TextMeshProUGUI label; //Field offset: 0x138
	[SerializeField]
	private TextMeshProUGUI description; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TextMeshProUGUI eventScoreText; //Field offset: 0x148
	[SerializeField]
	private TextMeshProUGUI eventLootText; //Field offset: 0x150
	[SerializeField]
	[Space]
	private GameObject iconQuest; //Field offset: 0x158
	[SerializeField]
	private GameObject iconOther; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GameObject descriptionMissionState; //Field offset: 0x168
	[SerializeField]
	private GameObject descriptionEventScoreState; //Field offset: 0x170
	[SerializeField]
	private GameObject descriptionEventLootState; //Field offset: 0x178
	[SerializeField]
	[Space]
	private CanvasGroup acceptIcon; //Field offset: 0x180
	[SerializeField]
	private GameObject splashIcon; //Field offset: 0x188
	[SerializeField]
	[Space]
	private DefaultButton button; //Field offset: 0x190
	[Header("Fragments Received Panel")]
	[SerializeField]
	private GameObject fragmentsReceivedPanel; //Field offset: 0x198
	[SerializeField]
	private DownloadImage fragmentCardImage; //Field offset: 0x1A0
	[SerializeField]
	private Image fragmentBorderImage; //Field offset: 0x1A8
	[SerializeField]
	private TMP_Text fragmentsCount; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text fragmentUserInfoText; //Field offset: 0x1B8
	private IConfig _config; //Field offset: 0x1C0
	private ILocalization _localization; //Field offset: 0x1C8
	private IConfigSoftCurrency _configSoftCurrency; //Field offset: 0x1D0
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x1D8
	private IDataModelMission _missionData; //Field offset: 0x1E0
	private IConfigLiveOpsEvent _eventConfig; //Field offset: 0x1E8
	private Sequence _moveTween; //Field offset: 0x1F0
	private readonly string _cardSpriteFormat; //Field offset: 0x1F8
	private readonly string _guildsLocalizeKey; //Field offset: 0x200

	public static event Func<Boolean> OnClickNotificationWindow
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public NotificationWindow() { }

	[CompilerGenerated]
	private void <OnClick>b__42_0() { }

	[CompilerGenerated]
	private void <ShowNotification>b__41_0() { }

	[CompilerGenerated]
	private void <ShowNotification>b__41_1() { }

	[CompilerGenerated]
	private void <ShowNotification>b__41_2() { }

	[CompilerGenerated]
	private void <ShowNotification>b__41_3() { }

	[CompilerGenerated]
	public static void add_OnClickNotificationWindow(Func<Boolean> value) { }

	public virtual void DisableCanvases() { }

	public virtual void EnableCanvases() { }

	public virtual WindowType get_WindowType() { }

	public void OnClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	[CompilerGenerated]
	public static void remove_OnClickNotificationWindow(Func<Boolean> value) { }

	protected virtual void ResetWindow() { }

	public virtual void SetOrderCanvases(int order) { }

	private void SetupDefaultMissionPanel() { }

	private void SetupEventMissionPanel() { }

	private void SetupFragmentsReceivedPanel() { }

	private void SetupMissionCompletePanel() { }

	private void ShowNotification() { }

}

