namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarChampionsPopUp : BaseWindowWithData<GuildWarChampionsPopUpData>, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Int32> <>9__30_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__31_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__36_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, String> <>9__36_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__37_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, String> <>9__37_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__38_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, String> <>9__38_1; //Field offset: 0x40
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, String> <>9__38_4; //Field offset: 0x48
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__43_0; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <IsFull>b__43_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal bool <OnAutoChampionsAsync>b__38_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal string <OnAutoChampionsAsync>b__38_1(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal string <OnAutoChampionsAsync>b__38_4(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal bool <OnUserDeselectedHandlerAsync>b__37_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal string <OnUserDeselectedHandlerAsync>b__37_1(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal bool <OnUserSelectedHandlerAsync>b__36_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal string <OnUserSelectedHandlerAsync>b__36_1(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal int <SetupTopPanel>b__30_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal bool <UpdateChampionsCount>b__31_0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		[Nullable(0)]
		public List<String> selectedUserIds; //Field offset: 0x10
		[Nullable(0)]
		public GuildWarChampionsPopUp <>4__this; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		[NullableContext(0)]
		internal bool <OnAutoChampionsAsync>b__2(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal BigNumber <OnAutoChampionsAsync>b__3(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public NetworkUserInfo userInfo; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <OnGuildWarsChanged>b__0(NetworkGuildWarChampion champion) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		[NullableContext(0)]
		internal bool <RefreshGrid>b__0(DynamicElement<GuildWarChampionUserPanel, GuildWarChampionsPopUpDynamicController> c) { }

	}

	[CompilerGenerated]
	private struct <OnAutoChampionsAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarChampionsPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnUserDeselectedHandlerAsync>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarChampionsPopUp <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private List<String> <selectedUserIds>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnUserSelectedHandlerAsync>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarChampionsPopUp <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private List<String> <selectedUserIds>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshGrid>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarChampionsPopUp <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<NetworkGuildWarChampion> champions; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string PointsFormat = "<sprite name=Skull_gw> {0}"; //Field offset: 0x0
	[Header("Controller")]
	[SerializeField]
	private GameObject descriptionPanel; //Field offset: 0x120
	[SerializeField]
	private GameObject guildInfoPanel; //Field offset: 0x128
	[SerializeField]
	private GuildIconName guildIcon; //Field offset: 0x130
	[SerializeField]
	private TMP_Text guildPoints; //Field offset: 0x138
	[SerializeField]
	private GameObject guildPointsPanel; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GuildWarAmountPanel championsAmountPanel; //Field offset: 0x148
	[SerializeField]
	private GuildWarAmountPanel attacksAmountPanel; //Field offset: 0x150
	[SerializeField]
	private GuildWarAmountPanel decksAmountPanel; //Field offset: 0x158
	[SerializeField]
	private GuildWarAmountPanel powersAmountPanel; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GuildWarChampionsPopUpDynamicGrid usersGrid; //Field offset: 0x168
	[SerializeField]
	private EffectScroll usersScroll; //Field offset: 0x170
	[SerializeField]
	[Space]
	private GameObject emptyChampionsPanel; //Field offset: 0x178
	[SerializeField]
	private GameObject autoChampionsState; //Field offset: 0x180
	[SerializeField]
	private SwapStateButton autoChampionsButton; //Field offset: 0x188
	private IFeatureGuilds _featureGuilds; //Field offset: 0x190
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x198
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1A0
	private readonly string InfoLocKey; //Field offset: 0x1A8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarChampionsPopUp() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private int ChampionSort(GuildWarChampionsPopUpDynamicController x, GuildWarChampionsPopUpDynamicController y) { }

	public virtual WindowType get_WindowType() { }

	private bool IsFull() { }

	private bool IsSelectable() { }

	[AsyncStateMachine(typeof(<OnAutoChampionsAsync>d__38))]
	private UniTask OnAutoChampionsAsync(CancellationToken token) { }

	public void OnAutoChampionsTap() { }

	public virtual void OnCreate() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildIconTap() { }

	private void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	private void OnRoleChanged(bool isPromoted) { }

	public void OnScorePanelTap() { }

	private void OnUserDeselectedHandler(NetworkGuildWarChampion champion) { }

	[AsyncStateMachine(typeof(<OnUserDeselectedHandlerAsync>d__37))]
	private UniTask OnUserDeselectedHandlerAsync(NetworkGuildWarChampion champion, CancellationToken token) { }

	private void OnUserSelectedHandler(NetworkGuildWarChampion champion) { }

	[AsyncStateMachine(typeof(<OnUserSelectedHandlerAsync>d__36))]
	private UniTask OnUserSelectedHandlerAsync(NetworkGuildWarChampion champion, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RefreshGrid>d__41))]
	private UniTask RefreshGrid(IEnumerable<NetworkGuildWarChampion> champions, CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void SetupScroll() { }

	private void SetupTopPanel() { }

	private void UpdateChampionsCount() { }

}

