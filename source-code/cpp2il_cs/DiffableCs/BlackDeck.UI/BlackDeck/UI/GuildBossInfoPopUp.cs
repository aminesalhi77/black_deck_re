namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossInfoPopUp : BaseWindowWithData<GuildBossInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <SetupAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildBossInfoPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x128
	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty; //Field offset: 0x130
	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0x138
	[SerializeField]
	private GuildBossInfo guildBossInfo; //Field offset: 0x140
	[SerializeField]
	private Transform skillRoot; //Field offset: 0x148
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x150
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x158
	private IConfigGuildBoss _bossConfig; //Field offset: 0x160
	private IConfigGuildBossDifficulty _bossDifficultConfig; //Field offset: 0x168
	private IDeckCard _deckCard; //Field offset: 0x170
	private readonly List<SkillPanel> _skillPanels; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnCardInfoTap() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__18))]
	private UniTask SetupAsync(CancellationToken token) { }

}

