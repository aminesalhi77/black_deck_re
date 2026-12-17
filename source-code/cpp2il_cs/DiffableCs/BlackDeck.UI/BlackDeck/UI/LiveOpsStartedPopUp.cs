namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LiveOpsStartedPopUp : BaseWindowWithData<LiveOpsWindowData>
{
	[SerializeField]
	[Space]
	private DownloadImage banner; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TextMeshProUGUI label; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI bar; //Field offset: 0x130
	[SerializeField]
	private TextMeshProUGUI description; //Field offset: 0x138
	[SerializeField]
	private DefaultButton yellowButton; //Field offset: 0x140
	[SerializeField]
	private TextMeshProUGUI yellowButtonText; //Field offset: 0x148
	[SerializeField]
	private DefaultButton violetButton; //Field offset: 0x150
	[SerializeField]
	private TextMeshProUGUI violetButtonText; //Field offset: 0x158
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x160
	[SerializeField]
	private RectTransform scrollRect; //Field offset: 0x168
	[SerializeField]
	private RectTransform barRect; //Field offset: 0x170
	[SerializeField]
	[Space]
	private LiveOpsRulesPanel liveOpsRulesPanel; //Field offset: 0x178
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x180
	private IConfigLiveOpsEvent _liveOpsConfig; //Field offset: 0x188

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LiveOpsStartedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnActionButtonTap() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

