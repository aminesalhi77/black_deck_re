namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DefenseOffenseWindow : BaseWindowWithData<GuildWarWindowData>, ITopPanelWindow, IGuildWindow
{
	private const string LocKey = "Windows.Guilds.GuildWar.DefenseOffenseWindow."; //Field offset: 0x0
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x128
	[SerializeField]
	private GameObject warOverPanel; //Field offset: 0x130
	[SerializeField]
	private TMP_Text warOverText; //Field offset: 0x138
	[SerializeField]
	private Castle defenseCastle; //Field offset: 0x140
	[SerializeField]
	private Castle offenseCastle; //Field offset: 0x148
	[SerializeField]
	private TwoPageSwapScroll twoPageSwapScroll; //Field offset: 0x150
	[SerializeField]
	private GameObject timerState; //Field offset: 0x158
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x160
	[SerializeField]
	private GuildWarPointsBar pointsBar; //Field offset: 0x168
	private readonly List<NetworkGuildWarAction> _inFightActions; //Field offset: 0x170
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x178
	private IFeatureGuilds _featureGuilds; //Field offset: 0x180
	private IFeatureTimer _featureTimer; //Field offset: 0x188
	private IFeatureTutorial _featureTutorial; //Field offset: 0x190
	private bool _isSubscriptionTimer; //Field offset: 0x198

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public DefenseOffenseWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnTimerUpdated>b__34_0(NetworkGuildWarAction action) { }

	protected virtual void AfterClose() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAfterCloseWindow(IBaseWindow baseWindow) { }

	public virtual void OnCreate() { }

	public void OnGuildIconTap(bool isEnemy) { }

	private void OnGuildWarsChanged() { }

	public void OnInfoButtonTap() { }

	protected virtual void OnOpen() { }

	private void OnOpenWindow(IBaseWindow baseWindow) { }

	private void OnPageChanged(int pageIndex) { }

	private void OnTimerUpdated() { }

	public void OnTopWarriorsTap() { }

	public virtual void OnVisible() { }

	public void OnWarLogTap() { }

	public void OpenGuildChatOnClick() { }

	protected virtual void ResetWindow() { }

	private void SetupCastles(NetworkGuildWarInfo warInfo) { }

	private void SubscriptionTimer() { }

	private void TriggerOpen() { }

	private void UnSubscriptionTimer() { }

	private void UpdateInfo() { }

	private void UpdateTwoPageSwapScrollActive() { }

}

