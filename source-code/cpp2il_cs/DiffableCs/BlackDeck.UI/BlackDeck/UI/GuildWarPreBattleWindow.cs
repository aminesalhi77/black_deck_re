namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarPreBattleWindow : BaseWindowWithData<GuildWarPreBattleWindowData>, IGuildWindow, IGuildWarPreBattleWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__31_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__37_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <StartBattle>b__37_2(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <UpdateEnemyDeck>b__31_0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public IDataModelCard card; //Field offset: 0x10

		public <>c__DisplayClass37_0() { }

		[NullableContext(0)]
		internal bool <StartBattle>b__3(string deadCard) { }

	}

	[CompilerGenerated]
	private struct <StartBattle>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarPreBattleWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private int <defenderPositionRaw>5__2; //Field offset: 0x28
		private GuildWarPosition <defenderPosition>5__3; //Field offset: 0x2C
		private int <deckIndex>5__4; //Field offset: 0x30
		[Nullable(0)]
		private NetworkGuildWarChampion <championAttacker>5__5; //Field offset: 0x38
		[Nullable(0)]
		private NetworkGuildWarChampion <championDefender>5__6; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDeckCard> <defenderBattleStartCards>5__7; //Field offset: 0x48
		private int <defenderBattleStartDp>5__8; //Field offset: 0x50
		[Nullable(0)]
		private NetworkGuildWarAction <resultAction>5__9; //Field offset: 0x58
		[Nullable(0)]
		private DataRequestGuildWarStartBattle <request>5__10; //Field offset: 0x60
		private Awaiter <>u__1; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<NetworkGuildWarAction> <>u__2; //Field offset: 0x78
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildWarStartBattle> <>u__3; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Controller")]
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x128
	[SerializeField]
	private TMP_Text bastionHeaderText; //Field offset: 0x130
	[SerializeField]
	private GuildWarPreBattleEnemyInfo enemyInfo; //Field offset: 0x138
	[SerializeField]
	private DecksPreBattlePanel enemyDecks; //Field offset: 0x140
	[SerializeField]
	private DecksPreBattlePanel myDecks; //Field offset: 0x148
	[SerializeField]
	private TMP_Text attackCostText; //Field offset: 0x150
	[SerializeField]
	private SwapStateButton attackButton; //Field offset: 0x158
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x160
	[SerializeField]
	private HintScrollEffect hintScrollEffect; //Field offset: 0x168
	private IFeatureGuilds _featureGuilds; //Field offset: 0x170
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x178
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x180
	private IFeatureApplication _featureApplication; //Field offset: 0x188
	private IFeatureTimer _featureTimer; //Field offset: 0x190
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x198
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1A0
	private IFeatureDecks _featureDecks; //Field offset: 0x1A8
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x1B0
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x1B8
	private IFeatureCardsStats _featureCardsStats; //Field offset: 0x1C0
	[Nullable(2)]
	private string _currentWarId; //Field offset: 0x1C8
	private UniTask _fightTask; //Field offset: 0x1D0
	private bool _waitAdInterstitial; //Field offset: 0x1E0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarPreBattleWindow() { }

	[CompilerGenerated]
	private bool <StartBattle>b__37_1() { }

	[CompilerGenerated]
	private IBaseWindow <StartBattle>g__OnShow|37_0() { }

	public virtual WindowType get_WindowType() { }

	public override bool IsMatchingChampion(string championId, int position) { }

	private void OnAfterInterstitial() { }

	public void OnAttackTap() { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	public virtual void OnCreate() { }

	private void OnGuildWarsChangedHandler() { }

	protected virtual void OnOpen() { }

	public void OnOutOfAttemptsTap() { }

	private void OnTimerUpdated() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void ScrollHint() { }

	private void ShowCantEnterPopUp(bool isOutOfAttempts) { }

	[AsyncStateMachine(typeof(<StartBattle>d__37))]
	private UniTask StartBattle(CancellationToken token) { }

	public override void UpdateEnemyDeck(NetworkGuildWarChampion championDefender) { }

}

