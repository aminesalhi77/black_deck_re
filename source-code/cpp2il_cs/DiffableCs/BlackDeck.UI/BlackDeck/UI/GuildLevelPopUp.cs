namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildLevelPopUp : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigGuildLevelData, Int32> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnOpen>b__12_0(IConfigGuildLevelData c) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildLevelPopUp <>4__this; //Field offset: 0x20
		public int panelIndex; //Field offset: 0x28
		public bool isMaxLevel; //Field offset: 0x2C
		[Nullable(0)]
		private GuildLevelPanel <element>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string ExpPointerFormat = "<sprite name=GuildExp> {0}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private ScrollRect scrollRect; //Field offset: 0x118
	[SerializeField]
	[Space]
	private float scrollMoveTime; //Field offset: 0x120
	[SerializeField]
	[Space]
	private GameObject expPointerState; //Field offset: 0x128
	[SerializeField]
	private RectTransform expPointerRect; //Field offset: 0x130
	[SerializeField]
	private TMP_Text expPointerText; //Field offset: 0x138
	private readonly List<GuildLevelPanel> _panels; //Field offset: 0x140
	private IFeatureGuilds _featureGuilds; //Field offset: 0x148
	private Vector2 _scrollAnchorPos; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildLevelPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void PrepareDynamicControllers(int guildLevel, int guildExp, IOrderedEnumerable<IConfigGuildLevelData> sortedConfigs) { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__13))]
	private UniTask SetupAsync(int panelIndex, bool isMaxLevel, CancellationToken token) { }

}

