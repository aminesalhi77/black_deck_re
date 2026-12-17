namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossPreBattleWindow : BaseWindowWithData<GuildBossDifficultyWindowData>, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private struct <StartBattle>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildBossPreBattleWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x128
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text costText; //Field offset: 0x138
	[SerializeField]
	private SwapStateButton fightButton; //Field offset: 0x140
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x148
	[SerializeField]
	private TimerBarUI disabledTimerBar; //Field offset: 0x150
	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty; //Field offset: 0x158
	[SerializeField]
	private GuildBossInfo guildBossInfo; //Field offset: 0x160
	[SerializeField]
	private DecksPreBattlePanel decksPanel; //Field offset: 0x168
	[SerializeField]
	private Transform cardsRoot; //Field offset: 0x170
	[SerializeField]
	private HintScrollEffect hintScrollEffect; //Field offset: 0x178
	private IFeatureGuilds _featureGuilds; //Field offset: 0x180
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x188
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x190
	private IFeaturePreBattleWindows _featurePreBattleWindow; //Field offset: 0x198
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x1A0
	private IFeatureTimer _featureTimer; //Field offset: 0x1A8
	private IFeatureDecks _featureDecks; //Field offset: 0x1B0
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x1B8
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x1C0
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x1C8
	private IConfigGuildBoss _bossConfig; //Field offset: 0x1D0
	private IConfigGuildBossDifficulty _bossDifficultyConfig; //Field offset: 0x1D8
	private readonly List<StageInfoCardUI> _cards; //Field offset: 0x1E0
	private bool _waitAdInterstitial; //Field offset: 0x1E8
	private UniTask _fightTask; //Field offset: 0x1F0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossPreBattleWindow() { }

	[CompilerGenerated]
	private bool <StartBattle>b__40_1() { }

	[CompilerGenerated]
	private IBaseWindow <StartBattle>g__OnShow|40_0() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAfterInterstitial() { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	public virtual void OnCreate() { }

	public void OnFightTap() { }

	private void OnGuildBossesChanged() { }

	private void OnGuildBossesStateChanged() { }

	protected virtual void OnOpen() { }

	public void OnOutOfEnergyTap() { }

	private void OnTimerUpdated() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void ScrollHint() { }

	private void ShowCantEnterPopUp() { }

	[AsyncStateMachine(typeof(<StartBattle>d__40))]
	private UniTask StartBattle(CancellationToken token) { }

	private void UpdateInfo() { }

}

