namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarGodVictoryDefeatWindow : VictoryDefeatWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__30_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__32_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__36_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <AnimationStage7>b__36_0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <OnOpen>b__30_0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <SetupEnemy>b__32_0(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		[Nullable(0)]
		public GuildWarGodVictoryDefeatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal void <OnContinueTapAsync>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_1
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass38_1() { }

		internal void <OnContinueTapAsync>b__1() { }

		internal bool <OnContinueTapAsync>b__2() { }

	}

	[CompilerGenerated]
	private struct <OnContinueTapAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarGodVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass38_0 <>8__1; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitHide>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarGodVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string HpTextFormat = "<sprite name=HealthIcon> <color=#ffc1c2>{0}</color>/{1}"; //Field offset: 0x0
	private const string InfoLocKey = "Info.Guilds.GuildWar.VictoryDefeatWindow."; //Field offset: 0x0
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x1F0
	[Header("Controller")]
	[SerializeField]
	private GuildWarPointsBar guildPointsBar; //Field offset: 0x1F8
	[SerializeField]
	private TMP_Text damageText; //Field offset: 0x200
	[Header("Enemy")]
	[SerializeField]
	private GameObject enemyVictoryBar; //Field offset: 0x208
	[SerializeField]
	private UserIcon enemyUserIcon; //Field offset: 0x210
	[SerializeField]
	private TMP_Text enemyNameText; //Field offset: 0x218
	[SerializeField]
	private EffectGradientText enemyNameEffect; //Field offset: 0x220
	[SerializeField]
	private TMP_Text enemyDeckPowerText; //Field offset: 0x228
	[SerializeField]
	private AltarHPProgressPanel altarHpProgressPanel; //Field offset: 0x230
	[SerializeField]
	private GuildWarGodVictoryDefeatCardsPanel enemyCardsPanel; //Field offset: 0x238
	[Header("Player")]
	[SerializeField]
	private GameObject playerVictoryBar; //Field offset: 0x240
	[SerializeField]
	private UserIcon playerUserIcon; //Field offset: 0x248
	[SerializeField]
	private TMP_Text playerNameText; //Field offset: 0x250
	[SerializeField]
	private EffectGradientText playerNameEffect; //Field offset: 0x258
	[SerializeField]
	private TMP_Text playerDeckPowerText; //Field offset: 0x260
	[SerializeField]
	private TMP_Text playerPointsText; //Field offset: 0x268
	[SerializeField]
	private RectTransform playerPointsPanelRect; //Field offset: 0x270
	[SerializeField]
	private GameObject playerPointsPanelState; //Field offset: 0x278
	private GuildWarGodVictoryDefeatWindowData _windowData; //Field offset: 0x280
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x288
	private IFeatureGuilds _featureGuilds; //Field offset: 0x290
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x298
	private IFeaturePlayer _featurePlayer; //Field offset: 0x2A0
	private IFeatureCardsStats _featureCardsStats; //Field offset: 0x2A8
	private bool _isWarState; //Field offset: 0x2B0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarGodVictoryDefeatWindow() { }

	[CompilerGenerated]
	private bool <WaitHide>b__39_0() { }

	protected virtual void AnimationStage7() { }

	public virtual WindowType get_WindowType() { }

	public void OnBattleScoreTap() { }

	[AsyncStateMachine(typeof(<OnContinueTapAsync>d__38))]
	private UniTask OnContinueTapAsync(CancellationToken token) { }

	public void OnContinueTapHandler() { }

	public virtual void OnCreate() { }

	private void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupEnemy() { }

	private void SetupPlayer() { }

	[AsyncStateMachine(typeof(<WaitHide>d__39))]
	private UniTask WaitHide(CancellationToken token) { }

}

