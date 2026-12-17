namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RankUpWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IRankLock, Boolean> <>9__41_0; //Field offset: 0x8
		[Nullable(0)]
		public static TweenCallback <>9__46_0; //Field offset: 0x10
		[Nullable(0)]
		public static TweenCallback <>9__46_2; //Field offset: 0x18
		[Nullable(0)]
		public static TweenCallback <>9__46_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <PlayAppearAnimation>b__46_0() { }

		internal void <PlayAppearAnimation>b__46_2() { }

		internal void <PlayAppearAnimation>b__46_3() { }

		[NullableContext(0)]
		internal bool <SetRank>b__41_0(IRankLock u) { }

	}

	private const string VALUE_NEW_FORMAT = "<sprite name=Arrow> {0}"; //Field offset: 0x0
	[Header("Unique")]
	[SerializeField]
	private TextMeshProUGUI rankText; //Field offset: 0x118
	[SerializeField]
	[Space]
	private TextMeshProUGUI staminaText; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI[] upgradesTextsOld; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI[] upgradesTextsNew; //Field offset: 0x130
	[SerializeField]
	private GameObject unlockState; //Field offset: 0x138
	[SerializeField]
	private TextMeshProUGUI unlockText; //Field offset: 0x140
	[SerializeField]
	private LootPanel lootPanel; //Field offset: 0x148
	[SerializeField]
	[Space]
	private RectTransform effectRoot; //Field offset: 0x150
	[SerializeField]
	private RectTransform leftWingTr; //Field offset: 0x158
	[SerializeField]
	private RectTransform rightWingTr; //Field offset: 0x160
	[SerializeField]
	private RectTransform wingsRoot; //Field offset: 0x168
	[SerializeField]
	private RectTransform circleRoot; //Field offset: 0x170
	[SerializeField]
	private RectTransform titleRoot; //Field offset: 0x178
	[SerializeField]
	private CanvasGroup infoRoot; //Field offset: 0x180
	[SerializeField]
	private CanvasGroup effectCanvas; //Field offset: 0x188
	[SerializeField]
	private CanvasGroup fxCanvas; //Field offset: 0x190
	[SerializeField]
	private CanvasGroup titleCanvas; //Field offset: 0x198
	[SerializeField]
	[Space]
	private UIShiny titleShiny; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private CanvasGroup bg; //Field offset: 0x1A8
	private Action _buttonAction; //Field offset: 0x1B0
	private bool _animated; //Field offset: 0x1B8
	private int _rank; //Field offset: 0x1BC
	private int _lastStage; //Field offset: 0x1C0
	private int _lastRank; //Field offset: 0x1C4
	private IFeatureResources _featureResources; //Field offset: 0x1C8
	private IFeatureRewards _featureRewards; //Field offset: 0x1D0
	private IFeaturePlayer _featurePlayer; //Field offset: 0x1D8
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1E0
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x1E8
	private IFeatureRank _featureRank; //Field offset: 0x1F0
	private List<IDataModelItem> _items; //Field offset: 0x1F8
	private Sequence _startAnimation; //Field offset: 0x200
	private Quaternion _leftWingTrRotation; //Field offset: 0x208
	private Quaternion _rightWingTrRotation; //Field offset: 0x218

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public RankUpWindow() { }

	[CompilerGenerated]
	private void <OnNextClicked>g__Action1|48_0() { }

	[CompilerGenerated]
	private void <OnNextClicked>g__Action2|48_1() { }

	[CompilerGenerated]
	private void <PlayAppearAnimation>b__46_1() { }

	[CompilerGenerated]
	private void <PlayAppearAnimation>b__46_4() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void Cache() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnNextClicked() { }

	protected virtual void OnOpen() { }

	private void PlayAppearAnimation() { }

	protected virtual void ResetWindow() { }

	private void SetRank() { }

	public void SetupAction(Action buttonAction = null) { }

}

