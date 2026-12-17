namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossMapWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <OnOpen>b__0(GuildBossTypeAndPanel pair) { }

	}

	[NullableContext(0)]
	internal class GuildBossTypeAndPanel
	{
		public GuildBossType id; //Field offset: 0x10
		[Nullable(1)]
		public GuildBossMapPanel panel; //Field offset: 0x18

		public GuildBossTypeAndPanel() { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private GuildIcon guildIcon; //Field offset: 0x120
	[SerializeField]
	private DownloadImage backgroundTopImage; //Field offset: 0x128
	[SerializeField]
	private DownloadImage backgroundBotomImage; //Field offset: 0x130
	[SerializeField]
	[Space]
	private List<GuildBossTypeAndPanel> bosses; //Field offset: 0x138
	private IFeatureGuilds _featureGuilds; //Field offset: 0x140
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x148

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossMapWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnGuildTap() { }

	public void OnInfoTap() { }

	protected virtual void OnOpen() { }

	public void OpenGuildChatOnClick() { }

	protected virtual void ResetWindow() { }

}

