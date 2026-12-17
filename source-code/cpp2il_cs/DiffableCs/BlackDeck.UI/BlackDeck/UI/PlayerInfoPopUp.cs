namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PlayerInfoPopUp : BaseWindow
{
	[CompilerGenerated]
	private struct <UpdateArenaPlayerAsync>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public PlayerInfoPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action OnLeagueInfo; //Field offset: 0x0
	[SerializeField]
	protected ArenaPlayerInfo arenaPlayerInfo; //Field offset: 0x118
	[SerializeField]
	private GuildPanel guildPanel; //Field offset: 0x120
	[SerializeField]
	protected DecksPanel enemyDecks; //Field offset: 0x128
	[SerializeField]
	private GameObject guildPanelState; //Field offset: 0x130
	[SerializeField]
	private GameObject backedState; //Field offset: 0x138
	[SerializeField]
	protected DefaultButton leagueButton; //Field offset: 0x140
	[SerializeField]
	private TMP_Text backedText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text deckNameText; //Field offset: 0x150
	protected IFeatureCardCollection FeatureCardCollection; //Field offset: 0x158
	protected bool AttackDeck; //Field offset: 0x160
	protected NetworkGuildWarChampion Champion; //Field offset: 0x168
	protected int DeckIndex; //Field offset: 0x170
	protected bool ForceSelectButtonsState; //Field offset: 0x174
	protected readonly ArenaPlayerInfoUpdater EnemyPlayerUpdater; //Field offset: 0x178
	protected readonly GuildInfoUpdater GuildInfoUpdater; //Field offset: 0x180
	private bool _isPlayerInfoUpdated; //Field offset: 0x188
	[Nullable(2)]
	private IDataModelArenaLog _log; //Field offset: 0x190
	private bool _isUpdateArenaPlayer; //Field offset: 0x198
	private UniTask _updateTask; //Field offset: 0x1A0

	public static event Action OnLeagueInfo
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public PlayerInfoPopUp() { }

	[CompilerGenerated]
	public static void add_OnLeagueInfo(Action value) { }

	protected void CardPreBattleTap(CardUI card) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnLeagueInfoTap() { }

	[CompilerGenerated]
	public static void remove_OnLeagueInfo(Action value) { }

	protected virtual void ResetWindow() { }

	public override void Setup(IDataModelArenaPlayer enemyPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, NetworkGuildWarChampion champion = null, int deckIndex = -1, bool forceSelectButtonsState = false, IDataModelArenaLog log = null) { }

	private void Update() { }

	protected void UpdateArenaPlayer() { }

	[AsyncStateMachine(typeof(<UpdateArenaPlayerAsync>d__28))]
	private UniTask UpdateArenaPlayerAsync(CancellationToken token) { }

	protected void UpdateGuild() { }

}

