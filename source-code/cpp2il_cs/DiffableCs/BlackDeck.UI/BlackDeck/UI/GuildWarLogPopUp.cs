namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarLogPopUp : BaseWindowWithData<GuildWarWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Boolean> <>9__26_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, DateTime> <>9__26_3; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <PrepareDynamicControllers>b__26_0(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal DateTime <PrepareDynamicControllers>b__26_3(NetworkGuildWarAction a) { }

	}

	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	[Space]
	private GameObject warOverState; //Field offset: 0x128
	[SerializeField]
	private GameObject warInProgressState; //Field offset: 0x130
	[SerializeField]
	private TimerBarUI warInProgressTimer; //Field offset: 0x138
	[SerializeField]
	[Space]
	private GuildWarPointsBar pointsBar; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x148
	[SerializeField]
	[Space]
	private GuildWarLogPopUpDynamicGrid offenceGrid; //Field offset: 0x150
	[SerializeField]
	private GuildWarLogPopUpDynamicGrid defenceGrid; //Field offset: 0x158
	[SerializeField]
	[Space]
	private EffectScroll scrollOffence; //Field offset: 0x160
	[SerializeField]
	private EffectScroll scrollDefence; //Field offset: 0x168
	[SerializeField]
	[Space]
	private GameObject emptyStateOffence; //Field offset: 0x170
	[SerializeField]
	private GameObject emptyStateDefence; //Field offset: 0x178
	private readonly List<GuildWarLogPopUpDynamicController> _offenceGridControllers; //Field offset: 0x180
	private readonly List<GuildWarLogPopUpDynamicController> _defenceGridControllers; //Field offset: 0x188
	private IFeatureGuilds _featureGuilds; //Field offset: 0x190
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x198
	private IFeatureTimer _featureTimer; //Field offset: 0x1A0
	private NetworkGuildWarInfo _warInfo; //Field offset: 0x1A8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarLogPopUp() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <PrepareDynamicControllers>b__26_1(NetworkGuildWarAction a) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <PrepareDynamicControllers>b__26_2(NetworkGuildWarAction a) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnGuildWarsChanged() { }

	public void OnLeftGuildIconTap() { }

	protected virtual void OnOpen() { }

	public void OnRightGuildIconTap() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	private void OnTimerUpdated() { }

	private void PrepareDynamicControllers(List<GuildWarLogPopUpDynamicController> gridControllers, bool isOffence, GuildWarLogPopUpDynamicGrid grid, EffectScroll scroll, GameObject emptyState) { }

	private void ResetScroll(EffectScroll scroll) { }

	private void ResetScrolls() { }

	protected virtual void ResetWindow() { }

}

