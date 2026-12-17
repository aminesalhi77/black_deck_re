namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarVictoryDefeatWindow : VictoryDefeatWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__25_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, ICardLevelProgress>, Int32> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetupEnemy>b__25_0(IDeckCard card) { }

		[NullableContext(0)]
		internal int <SetupPlayer>b__26_0(KeyValuePair<String, ICardLevelProgress> c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		[Nullable(0)]
		public IDeckCard enemyDeckCard; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		[NullableContext(0)]
		internal bool <SetupEnemy>b__1(KeyValuePair<String, ICardLevelProgress> enemyCardProgress) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public GuildWarVictoryDefeatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal void <OnContinueTapAsync>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_1
	{
		public bool wait; //Field offset: 0x10

		public <>c__DisplayClass29_1() { }

		internal void <OnContinueTapAsync>b__1() { }

		internal bool <OnContinueTapAsync>b__2() { }

	}

	[CompilerGenerated]
	private struct <OnContinueTapAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass29_0 <>8__1; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitHide>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarVictoryDefeatWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x1F0
	[Header("Controller")]
	[SerializeField]
	private GuildWarPointsBar guildPointsBar; //Field offset: 0x1F8
	[Header("Enemy")]
	[SerializeField]
	private GameObject enemyVictoryBar; //Field offset: 0x200
	[SerializeField]
	private UserIcon enemyUserIcon; //Field offset: 0x208
	[SerializeField]
	private TMP_Text enemyNameText; //Field offset: 0x210
	[SerializeField]
	private EffectGradientText enemyNameEffect; //Field offset: 0x218
	[SerializeField]
	private TMP_Text enemyDeckPowerText; //Field offset: 0x220
	[SerializeField]
	private GuildWarVictoryDefeatCardsPanel enemyCardsPanel; //Field offset: 0x228
	[Header("Player")]
	[SerializeField]
	private GameObject playerVictoryBar; //Field offset: 0x230
	[SerializeField]
	private UserIcon playerUserIcon; //Field offset: 0x238
	[SerializeField]
	private TMP_Text playerNameText; //Field offset: 0x240
	[SerializeField]
	private EffectGradientText playerNameEffect; //Field offset: 0x248
	[SerializeField]
	private TMP_Text playerDeckPowerText; //Field offset: 0x250
	[SerializeField]
	private TMP_Text playerPointsText; //Field offset: 0x258
	[SerializeField]
	private RectTransform playerPointsPanelRect; //Field offset: 0x260
	private GuildWarVictoryDefeatWindowData _windowData; //Field offset: 0x268
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x270
	private IFeatureGuilds _featureGuilds; //Field offset: 0x278
	private IFeatureDecks _featureDecks; //Field offset: 0x280
	private readonly string InfoLocKey; //Field offset: 0x288

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarVictoryDefeatWindow() { }

	[CompilerGenerated]
	private bool <WaitHide>b__30_0() { }

	public virtual WindowType get_WindowType() { }

	public void OnBattleScoreTap() { }

	[AsyncStateMachine(typeof(<OnContinueTapAsync>d__29))]
	private UniTask OnContinueTapAsync(CancellationToken token) { }

	public void OnContinueTapHandler() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupEnemy() { }

	private void SetupPlayer() { }

	[AsyncStateMachine(typeof(<WaitHide>d__30))]
	private UniTask WaitHide(CancellationToken token) { }

}

