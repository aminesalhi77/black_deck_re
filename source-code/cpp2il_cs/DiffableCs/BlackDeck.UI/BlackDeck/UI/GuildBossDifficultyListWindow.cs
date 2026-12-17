namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossDifficultyListWindow : BaseWindowWithData<GuildBossWindowData>, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public IConfigGuildBossDifficulty bossDifficultyConfig; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <OnOpen>b__0(GuildBossDifficultyAndPanel pair) { }

	}

	[NullableContext(0)]
	internal class GuildBossDifficultyAndPanel
	{
		public GuildBossDifficulty difficulty; //Field offset: 0x10
		[Nullable(1)]
		public GuildBossDifficultyPanel panel; //Field offset: 0x18

		public GuildBossDifficultyAndPanel() { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x128
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x138
	[SerializeField]
	private DownloadImage bannerImage; //Field offset: 0x140
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x148
	[SerializeField]
	private List<GuildBossDifficultyAndPanel> difficulties; //Field offset: 0x150
	[SerializeField]
	private GameObject timerState; //Field offset: 0x158
	[SerializeField]
	private GameObject bgDisabledState; //Field offset: 0x160
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x168
	[SerializeField]
	private TimerBarUI disabledTimerBar; //Field offset: 0x170
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x178
	private IFeatureTimer _featureTimer; //Field offset: 0x180
	private IConfigGuildBoss _bossConfig; //Field offset: 0x188
	private bool _isActiveState; //Field offset: 0x190

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossDifficultyListWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnInfoTap() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	public virtual void OnVisible() { }

	public void OpenGuildChatOnClick() { }

	protected virtual void ResetWindow() { }

}

