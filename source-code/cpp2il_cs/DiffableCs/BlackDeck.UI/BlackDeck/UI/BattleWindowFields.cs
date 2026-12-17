namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowFields : MonoBehaviour, IBattleWindowFields
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__159_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <StartZoomAnimationAsync>b__159_0() { }

	}

	[CompilerGenerated]
	private struct <ShowLuckAnimation>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleWindowFields <>4__this; //Field offset: 0x18
		public BattleTeamType teamType; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartZoomAnimationAsync>d__159 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public BattleWindowFields <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Base")]
	[SerializeField]
	private RectTransform mainRect; //Field offset: 0x20
	[Header("Background")]
	[SerializeField]
	private DownloadImage background; //Field offset: 0x28
	[SerializeField]
	[Space]
	private CanvasGroup enemyFade; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup allyFade; //Field offset: 0x38
	[Header("Deck positions")]
	[SerializeField]
	private RectTransform enemiesDeckPosition; //Field offset: 0x40
	[SerializeField]
	private RectTransform alliesDeckPosition; //Field offset: 0x48
	[Header("Deck card count")]
	[SerializeField]
	private TextMeshProUGUI enemiesDeckCountText; //Field offset: 0x50
	[SerializeField]
	private TextMeshProUGUI alliesDeckCountText; //Field offset: 0x58
	[Header("Cards positions")]
	[SerializeField]
	private List<RectTransformArray> enemiesCardsPosition; //Field offset: 0x60
	[SerializeField]
	private List<RectTransformArray> alliesCardsPosition; //Field offset: 0x68
	[SerializeField]
	[Space]
	private CanvasGroup enemiesCardsPositionCanvasGroup; //Field offset: 0x70
	[SerializeField]
	private CanvasGroup alliesCardsPositionCanvasGroup; //Field offset: 0x78
	[Header("Tex bar")]
	[SerializeField]
	private TextMeshProUGUI barText; //Field offset: 0x80
	[Header("FX")]
	[SerializeField]
	private RectTransform transformCardAllies; //Field offset: 0x88
	[SerializeField]
	private RectTransform transformCardEnemies; //Field offset: 0x90
	[SerializeField]
	[Space]
	private RectTransform fxTransformCard; //Field offset: 0x98
	[SerializeField]
	[Space]
	private RectTransform fxTransformDefault; //Field offset: 0xA0
	[SerializeField]
	private RectTransform fxTransformOverhead; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private RectTransform arrowTransformDefault; //Field offset: 0xB0
	[SerializeField]
	private RectTransform arrowTransformOverhead; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private RectTransform damageEffectTransform; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private BattleLuckFxController battleLuckFxController; //Field offset: 0xC8
	[Header("Buttons")]
	[SerializeField]
	private CanvasGroup leaveCanvas; //Field offset: 0xD0
	[SerializeField]
	[Space]
	private GameObject mainButtons; //Field offset: 0xD8
	[SerializeField]
	[Space]
	private RectTransform autoplay; //Field offset: 0xE0
	[SerializeField]
	private Image autoplayImage; //Field offset: 0xE8
	[SerializeField]
	private CanvasGroup autoplayCanvas; //Field offset: 0xF0
	[SerializeField]
	private CanvasGroup autoplayLight; //Field offset: 0xF8
	[SerializeField]
	private GameObject autoplayStateEnable; //Field offset: 0x100
	[SerializeField]
	private GameObject autoplayStateDisable; //Field offset: 0x108
	[SerializeField]
	[Space]
	private RectTransform x2; //Field offset: 0x110
	[SerializeField]
	private Image x2Image; //Field offset: 0x118
	[SerializeField]
	private TextMeshProUGUI x2Text; //Field offset: 0x120
	[SerializeField]
	private CanvasGroup x2Canvas; //Field offset: 0x128
	[SerializeField]
	private CanvasGroup x2Light; //Field offset: 0x130
	[SerializeField]
	[Space]
	private Sprite activeSprite; //Field offset: 0x138
	[SerializeField]
	private Sprite defaultSprite; //Field offset: 0x140
	[SerializeField]
	[Space]
	private BattleRedealCardsUI redealCardsUI; //Field offset: 0x148
	[Header("Base")]
	[SerializeField]
	private GameObject enemyDeck; //Field offset: 0x150
	[Header("Tower")]
	[SerializeField]
	private GameObject towerBarObject; //Field offset: 0x158
	[SerializeField]
	private TowerBattleBarUI towerBarUI; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GameObject towerBattleCheckpointObject; //Field offset: 0x168
	[SerializeField]
	private TowerBattleCheckpointUI towerBattleCheckpointUI; //Field offset: 0x170
	[Header("Arena")]
	[SerializeField]
	private GameObject enemyPanelObject; //Field offset: 0x178
	[SerializeField]
	private CanvasGroup enemyPanelCanvas; //Field offset: 0x180
	[SerializeField]
	private LeaderboardRankPanel enemyPanel; //Field offset: 0x188
	[Header("Debug")]
	[SerializeField]
	private BattleWindowDebug debugPanel; //Field offset: 0x190
	[Header("Gods")]
	[SerializeField]
	private RectTransform enemyAltarRect; //Field offset: 0x198
	[SerializeField]
	private RectTransform allyAltarRect; //Field offset: 0x1A0
	[SerializeField]
	private AltarHPProgressPanel enemyHPProgressPanel; //Field offset: 0x1A8
	[SerializeField]
	private AltarHPProgressPanel allyHPProgressPanel; //Field offset: 0x1B0
	[Header("Guild Boss")]
	[SerializeField]
	private RectTransform guildBossRect; //Field offset: 0x1B8
	[SerializeField]
	private GuildBossProgressChests guildBossProgressChests; //Field offset: 0x1C0
	[SerializeField]
	private RectTransform rectContent; //Field offset: 0x1C8
	private readonly Vector3[] _transformCorners; //Field offset: 0x1D0
	private Sequence _zoomTween; //Field offset: 0x1D8

	public Sprite ActiveSprite
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IRectTransformArray> AlliesCardsPosition
	{
		 get { } //Length: 8
	}

	public CanvasGroup AlliesCardsPositionCanvasGroup
	{
		 get { } //Length: 8
	}

	public TextMeshProUGUI AlliesDeckCountText
	{
		 get { } //Length: 8
	}

	public RectTransform AlliesDeckPosition
	{
		 get { } //Length: 8
	}

	public override RectTransform AllyAltarRect
	{
		 get { } //Length: 8
	}

	public CanvasGroup AllyFade
	{
		 get { } //Length: 8
	}

	public RectTransform ArrowTransformDefault
	{
		 get { } //Length: 8
	}

	public RectTransform ArrowTransformOverhead
	{
		 get { } //Length: 8
	}

	public RectTransform Autoplay
	{
		 get { } //Length: 8
	}

	public CanvasGroup AutoplayCanvas
	{
		 get { } //Length: 8
	}

	public Image AutoplayImage
	{
		 get { } //Length: 8
	}

	public CanvasGroup AutoplayLight
	{
		 get { } //Length: 8
	}

	public DownloadImage Background
	{
		 get { } //Length: 8
	}

	public RectTransform DamageEffectTransform
	{
		 get { } //Length: 8
	}

	public BattleWindowDebug DebugPanel
	{
		 get { } //Length: 8
	}

	public Sprite DefaultSprite
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IRectTransformArray> EnemiesCardsPosition
	{
		 get { } //Length: 8
	}

	public CanvasGroup EnemiesCardsPositionCanvasGroup
	{
		 get { } //Length: 8
	}

	public TextMeshProUGUI EnemiesDeckCountText
	{
		 get { } //Length: 8
	}

	public RectTransform EnemiesDeckPosition
	{
		 get { } //Length: 8
	}

	public override RectTransform EnemyAltarRect
	{
		 get { } //Length: 8
	}

	public override GameObject EnemyDeck
	{
		 get { } //Length: 8
	}

	public CanvasGroup EnemyFade
	{
		 get { } //Length: 8
	}

	public LeaderboardRankPanel EnemyPanel
	{
		 get { } //Length: 8
	}

	public CanvasGroup EnemyPanelCanvas
	{
		 get { } //Length: 8
	}

	public GameObject EnemyPanelObject
	{
		 get { } //Length: 8
	}

	public RectTransform FXTransformCard
	{
		 get { } //Length: 8
	}

	public RectTransform FXTransformDefault
	{
		 get { } //Length: 8
	}

	public RectTransform FXTransformOverhead
	{
		 get { } //Length: 8
	}

	public override RectTransform GuildBossRect
	{
		 get { } //Length: 8
	}

	public RectTransform MainRect
	{
		 get { } //Length: 8
	}

	public BattleRedealCardsUI RedealCardsUI
	{
		 get { } //Length: 8
	}

	public override GameObject TowerBarObject
	{
		 get { } //Length: 8
	}

	public override ITowerBattleBarUI TowerBarUI
	{
		 get { } //Length: 8
	}

	public override ITowerBattleCheckpointUI TowerBattleCheckpointUI
	{
		 get { } //Length: 8
	}

	public RectTransform X2
	{
		 get { } //Length: 8
	}

	public CanvasGroup X2Canvas
	{
		 get { } //Length: 8
	}

	public Image X2Image
	{
		 get { } //Length: 8
	}

	public CanvasGroup X2Light
	{
		 get { } //Length: 8
	}

	public TextMeshProUGUI X2Text
	{
		 get { } //Length: 8
	}

	public BattleWindowFields() { }

	public override RectTransform DeckPosition(BattleTeamType teamType) { }

	public void EnableEnemyPanel(bool isEnable) { }

	public RectTransform FXTransform(CardOrderEffectsType order) { }

	public Sprite get_ActiveSprite() { }

	public override IReadOnlyList<IRectTransformArray> get_AlliesCardsPosition() { }

	public CanvasGroup get_AlliesCardsPositionCanvasGroup() { }

	public TextMeshProUGUI get_AlliesDeckCountText() { }

	public RectTransform get_AlliesDeckPosition() { }

	public override RectTransform get_AllyAltarRect() { }

	public CanvasGroup get_AllyFade() { }

	public RectTransform get_ArrowTransformDefault() { }

	public RectTransform get_ArrowTransformOverhead() { }

	public RectTransform get_Autoplay() { }

	public CanvasGroup get_AutoplayCanvas() { }

	public Image get_AutoplayImage() { }

	public CanvasGroup get_AutoplayLight() { }

	public DownloadImage get_Background() { }

	public RectTransform get_DamageEffectTransform() { }

	public BattleWindowDebug get_DebugPanel() { }

	public Sprite get_DefaultSprite() { }

	public override IReadOnlyList<IRectTransformArray> get_EnemiesCardsPosition() { }

	public CanvasGroup get_EnemiesCardsPositionCanvasGroup() { }

	public TextMeshProUGUI get_EnemiesDeckCountText() { }

	public RectTransform get_EnemiesDeckPosition() { }

	public override RectTransform get_EnemyAltarRect() { }

	public override GameObject get_EnemyDeck() { }

	public CanvasGroup get_EnemyFade() { }

	public LeaderboardRankPanel get_EnemyPanel() { }

	public CanvasGroup get_EnemyPanelCanvas() { }

	public GameObject get_EnemyPanelObject() { }

	public RectTransform get_FXTransformCard() { }

	public RectTransform get_FXTransformDefault() { }

	public RectTransform get_FXTransformOverhead() { }

	public override RectTransform get_GuildBossRect() { }

	public RectTransform get_MainRect() { }

	public BattleRedealCardsUI get_RedealCardsUI() { }

	public override GameObject get_TowerBarObject() { }

	public override ITowerBattleBarUI get_TowerBarUI() { }

	public override ITowerBattleCheckpointUI get_TowerBattleCheckpointUI() { }

	public RectTransform get_X2() { }

	public CanvasGroup get_X2Canvas() { }

	public Image get_X2Image() { }

	public CanvasGroup get_X2Light() { }

	public TextMeshProUGUI get_X2Text() { }

	public override void HideRedealButton() { }

	public void OnCreate() { }

	private void ResetAnimation() { }

	public void ResetElement() { }

	private void ResetGods() { }

	private void ResetGuildBoss() { }

	public override void ResetLuckAnimation() { }

	public override void SetAllyAltarHp(int value, int maxValue) { }

	public override void SetAutoplayButton(bool state) { }

	public override void SetBarText(string text) { }

	public override void SetBattleSpeedText(int speed) { }

	public override void SetEnemyAltarHp(int value, int maxValue) { }

	public override void SetStateLeaveButtonCanvas(bool state) { }

	public override void SetStateMainButtons(bool state) { }

	public void SetupEnemyInfo(NetworkUserInfo userInfo, NetworkGuildInfo guildInfo) { }

	[AsyncStateMachine(typeof(<ShowLuckAnimation>d__50))]
	public override UniTask ShowLuckAnimation(BattleTeamType teamType, CancellationToken token) { }

	public override void StartZoomAnimation() { }

	[AsyncStateMachine(typeof(<StartZoomAnimationAsync>d__159))]
	private UniTask StartZoomAnimationAsync(CancellationToken token) { }

	public override RectTransform TransformCard(BattleTeamType teamType) { }

	public override void UpdateAllyAltarHp(int value, int maxValue) { }

	public override void UpdateEnemyAltarHp(int value, int maxValue) { }

	public override void UpdateGuildBossProgressChests(IConfigGuildBossReward rewardConfig, long score) { }

}

