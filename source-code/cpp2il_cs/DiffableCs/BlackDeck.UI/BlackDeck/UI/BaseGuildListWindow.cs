namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseGuildListWindow : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildInfo, GuildPanelDynamic> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal GuildPanelDynamic <GetSearchGuilds>b__28_0(NetworkGuildInfo guildInfo) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		[NullableContext(0)]
		internal bool <OnGuildChanged>b__0(GuildPanelDynamic c) { }

	}

	[CompilerGenerated]
	private struct <UpdateGuildsAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BaseGuildListWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"resetOpen", "resetLangTag"})]
		private Awaiter<ValueTuple<Boolean, Boolean>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private bool <IsUseFilters>k__BackingField; //Field offset: 0x111
	[SerializeField]
	private TMP_InputField nameInput; //Field offset: 0x118
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x120
	[SerializeField]
	protected GuildFilterPopUp filterPopUp; //Field offset: 0x128
	[SerializeField]
	private GameObject filterEnabledState; //Field offset: 0x130
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x138
	[SerializeField]
	protected GuildsLoadingDynamicScroll guildsLoadingDynamicScroll; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GameObject activeSearchButtonState; //Field offset: 0x148
	[SerializeField]
	private GameObject inactiveSearchButtonState; //Field offset: 0x150
	[SerializeField]
	private TMP_Text minCharactersText; //Field offset: 0x158
	protected IFeatureGuilds FeatureGuilds; //Field offset: 0x160
	protected IFeatureAlerts FeatureAlerts; //Field offset: 0x168
	protected IFeaturePlayer FeaturePlayer; //Field offset: 0x170

	public private bool IsUseFilters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	protected BaseGuildListWindow() { }

	[CompilerGenerated]
	public bool get_IsUseFilters() { }

	private List<GuildPanelDynamic> GetSearchGuilds() { }

	public virtual void OnCreate() { }

	private void OnFilterButtonRefresh() { }

	public void OnFilterButtonTap() { }

	private void OnFilterChanged(FilterGuildType type, string language) { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildFeaturesInfoTap() { }

	private char OnGuildNameValidate(string input, int charIndex, char addedChar) { }

	private void OnGuildsChanged() { }

	public void OnInputChanged() { }

	private void OnLoadingStart(bool isNext) { }

	protected virtual void OnOpen() { }

	public void OnSearchTap() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_IsUseFilters(bool value) { }

	private void UpdateGuilds() { }

	[AsyncStateMachine(typeof(<UpdateGuildsAsync>d__27))]
	private UniTaskVoid UpdateGuildsAsync(CancellationToken token) { }

}

