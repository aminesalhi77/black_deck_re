namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildLevelUpWindow : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TweenCallback <>9__36_0; //Field offset: 0x8
		[Nullable(0)]
		public static TweenCallback <>9__36_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <PlayAppearAnimation>b__36_0() { }

		internal void <PlayAppearAnimation>b__36_2() { }

	}

	[CompilerGenerated]
	private struct <GuildLevelUpRequestAsync>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildLevelUpWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildLevelUp> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x118
	[SerializeField]
	private CanvasGroup bgCanvasGroup; //Field offset: 0x120
	[SerializeField]
	private CanvasGroup effectCanvas; //Field offset: 0x128
	[SerializeField]
	private CanvasGroup fxCanvas; //Field offset: 0x130
	[SerializeField]
	private CanvasGroup titleCanvas; //Field offset: 0x138
	[SerializeField]
	[Space]
	private GuildIconName guildIconName; //Field offset: 0x140
	[SerializeField]
	[Space]
	private RectTransform effectRoot; //Field offset: 0x148
	[SerializeField]
	[Space]
	private RectTransform wingsRoot; //Field offset: 0x150
	[SerializeField]
	private RectTransform leftWingTr; //Field offset: 0x158
	[SerializeField]
	private RectTransform rightWingTr; //Field offset: 0x160
	[SerializeField]
	[Space]
	private RectTransform circleRoot; //Field offset: 0x168
	[SerializeField]
	[Space]
	private RectTransform titleRoot; //Field offset: 0x170
	[SerializeField]
	private TMP_Text reachedLevelText; //Field offset: 0x178
	[SerializeField]
	[Space]
	private UIShiny titleShiny; //Field offset: 0x180
	[SerializeField]
	[Space]
	private GameObject newFeaturesBlockState; //Field offset: 0x188
	[SerializeField]
	private GameObject rewardBlockSpaceState; //Field offset: 0x190
	[SerializeField]
	[Space]
	private LootPanel rewardLootPanel; //Field offset: 0x198
	[SerializeField]
	private EffectScroll newFeaturesScroll; //Field offset: 0x1A0
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1A8
	private IFeatureRewards _featureRewards; //Field offset: 0x1B0
	private IReadOnlyList<IDataModelItem> _mergedRewards; //Field offset: 0x1B8
	private int _newGuildLevel; //Field offset: 0x1C0
	private int _newShopSlotsCount; //Field offset: 0x1C4
	private readonly List<GuildLevelFeatureItem> _guildLevelFeatureItems; //Field offset: 0x1C8
	private bool _animated; //Field offset: 0x1D0
	private UniTask _levelUpRequestTask; //Field offset: 0x1D8
	private Sequence _startAnimation; //Field offset: 0x1E8
	private Quaternion _leftWingTrRotation; //Field offset: 0x1F0
	private Quaternion _rightWingTrRotation; //Field offset: 0x200

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildLevelUpWindow() { }

	[CompilerGenerated]
	private void <PlayAppearAnimation>b__36_1() { }

	private void AnimationCallback() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<GuildLevelUpRequestAsync>d__35))]
	private UniTask GuildLevelUpRequestAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnNextButtonTap() { }

	protected virtual void OnOpen() { }

	private void PlayAppearAnimation() { }

	protected virtual void ResetWindow() { }

}

