namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsItemPanel : PoolElement
{
	private const string LocalizeKey = "Windows.Event."; //Field offset: 0x0
	[SerializeField]
	private DownloadImage bannerImage; //Field offset: 0x50
	[SerializeField]
	[Space]
	private TMP_Text labelBigText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text labelSmallText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text stageCounter; //Field offset: 0x68
	[SerializeField]
	[Space]
	private TimerBarUI timerBar; //Field offset: 0x70
	[SerializeField]
	[Space]
	private GameObject newAlert; //Field offset: 0x78
	[SerializeField]
	[Space]
	private GameObject alertPanel; //Field offset: 0x80
	[SerializeField]
	private TMP_Text alertPanelCount; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GameObject tournamentIcon; //Field offset: 0x90
	[SerializeField]
	private GameObject godsIcon; //Field offset: 0x98
	[SerializeField]
	private RectTransform lockPanel; //Field offset: 0xA0
	[SerializeField]
	private CanvasGroup finishedPanelCanvasGroup; //Field offset: 0xA8
	[SerializeField]
	private Image blockPanel; //Field offset: 0xB0
	[CompilerGenerated]
	private string <ID>k__BackingField; //Field offset: 0xB8
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0xC0
	private IFeatureTimer _featureTimer; //Field offset: 0xC8
	private IFeatureCampaign _featureCampaign; //Field offset: 0xD0
	private LiveOpsStatus _status; //Field offset: 0xD8
	private LiveOpsLockStatus _lockStatus; //Field offset: 0xDC
	private IConfigLiveOpsEvent _eventConfig; //Field offset: 0xE0

	public private string ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LiveOpsItemPanel() { }

	[CompilerGenerated]
	public string get_ID() { }

	public void OnClick() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_ID(string value) { }

	public void Setup(string key) { }

	private void ShowLiveOpsLockInfo() { }

	public void UpdateEventStatus() { }

	private void UpdateStage() { }

	private void UpdateTimer() { }

}

