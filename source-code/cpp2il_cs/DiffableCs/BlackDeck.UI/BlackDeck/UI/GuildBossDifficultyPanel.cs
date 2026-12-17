namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossDifficultyPanel : BaseElement
{
	[CompilerGenerated]
	private struct <ChestClaimAsync>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildBossDifficultyPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"chestData", "rewards"})]
		private Awaiter<ValueTuple<IDataModelGuildBossChest, IReadOnlyList`1<IDataModelItem>>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenPreBattleWindow>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildBossDifficultyPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TopUsersAsync>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildBossDifficultyPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<IReadOnlyList<UserDamageInfo>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private Image lightImage; //Field offset: 0x30
	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty; //Field offset: 0x38
	[SerializeField]
	private TMP_Text damageText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text energyText; //Field offset: 0x48
	[SerializeField]
	private GuildBossHpPanel hpPanel; //Field offset: 0x50
	[SerializeField]
	private DefaultButton button; //Field offset: 0x58
	[SerializeField]
	private DefaultButton playersButton; //Field offset: 0x60
	[SerializeField]
	private SwapStateButton chestButton; //Field offset: 0x68
	[SerializeField]
	private GameObject bgNormalState; //Field offset: 0x70
	[SerializeField]
	private GameObject bgDisabledState; //Field offset: 0x78
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x80
	[SerializeField]
	private GameObject disabledPlayersState; //Field offset: 0x88
	[SerializeField]
	private GameObject energyState; //Field offset: 0x90
	[SerializeField]
	private GameObject lockState; //Field offset: 0x98
	[SerializeField]
	private Transform chestIconRoot; //Field offset: 0xA0
	[SerializeField]
	private GameObject chestIconState; //Field offset: 0xA8
	[SerializeField]
	private Animation chestAnimation; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private DownloadImage attackedUserIcon; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text attackedTimeText; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text attackedCountText; //Field offset: 0xC8
	[SerializeField]
	private GameObject attackedUserState; //Field offset: 0xD0
	[SerializeField]
	private GameObject attackedCountState; //Field offset: 0xD8
	private IFeatureGuilds _featureGuilds; //Field offset: 0xE0
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0xE8
	private IFeatureDecks _featureDecks; //Field offset: 0xF0
	private IFeatureTimer _featureTimer; //Field offset: 0xF8
	private IConfigGuildBoss _bossConfig; //Field offset: 0x100
	private IConfigGuildBossDifficulty _bossDifficultyConfig; //Field offset: 0x108
	private bool _isActiveState; //Field offset: 0x110
	private bool _isOpenState; //Field offset: 0x111
	private bool _isDisabledState; //Field offset: 0x112
	private bool _isChestState; //Field offset: 0x113
	private ProgressChest _chest; //Field offset: 0x118
	private NetworkUserInfo _userAttackedLast; //Field offset: 0x120
	private DateTime _userAttackedTime; //Field offset: 0x128

	public GuildBossDifficultyPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnGuildChanged>b__50_0(NetworkUserInfo u) { }

	[AsyncStateMachine(typeof(<ChestClaimAsync>d__48))]
	private UniTask ChestClaimAsync(CancellationToken token) { }

	public void OnChestTap() { }

	public virtual void OnCreate() { }

	private void OnGuildBossChestClaimed(GuildBossType bossType, GuildBossDifficulty difficulty) { }

	private void OnGuildBossesChanged() { }

	private void OnGuildBossesStateChanged() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnTap() { }

	private void OnTimerUpdated() { }

	public void OnTopUsersTap() { }

	[AsyncStateMachine(typeof(<OpenPreBattleWindow>d__39))]
	private UniTask OpenPreBattleWindow(CancellationToken token) { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig) { }

	[AsyncStateMachine(typeof(<TopUsersAsync>d__47))]
	private UniTask TopUsersAsync(CancellationToken token) { }

	private void UpdateInfo(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig) { }

	public void UpdateInfoCurrent() { }

}

