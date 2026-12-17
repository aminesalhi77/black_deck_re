//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class LoadingSceneController : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<ILoadingTask> <>9__20_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<ILoadingTask> <>9__20_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <GetCompleteTasks>b__20_0(ILoadingTask task0, ILoadingTask task1) { }

		internal int <GetCompleteTasks>b__20_1(ILoadingTask task0, ILoadingTask task1) { }

	}

	[SerializeField]
	[Space]
	private TextMeshProUGUI downloadText; //Field offset: 0x118
	[SerializeField]
	private TextMeshProUGUI playerID; //Field offset: 0x120
	[SerializeField]
	[Space]
	private Slider loadBar; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI versionText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text progressLabel; //Field offset: 0x138
	[SerializeField]
	private TMP_Text loadingLabel; //Field offset: 0x140
	[Nullable(2)]
	private Tween canvasTween; //Field offset: 0x148
	[Nullable(2)]
	private Tween loadBarTween; //Field offset: 0x150
	[Nullable(2)]
	private string _buildInfo; //Field offset: 0x158
	[Nullable(2)]
	private string _textDownload; //Field offset: 0x160
	[Nullable(2)]
	private string _playerId; //Field offset: 0x168
	private int _lastTasksExecute; //Field offset: 0x170
	private int _lastTasksComplete; //Field offset: 0x174
	private readonly List<ILoadingTask> _tasksExecuted; //Field offset: 0x178
	private readonly List<ILoadingTask> _tasksCompleted; //Field offset: 0x180

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LoadingSceneController() { }

	public void CopyPlayerID() { }

	public virtual WindowType get_WindowType() { }

	private static void GetCompleteTasks(IFeatureLoading loading, List<ILoadingTask> executed, List<ILoadingTask> completed) { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	public void OnSupportTap() { }

	public void Update() { }

	private void UpdateLoadBar(float pos) { }

}

