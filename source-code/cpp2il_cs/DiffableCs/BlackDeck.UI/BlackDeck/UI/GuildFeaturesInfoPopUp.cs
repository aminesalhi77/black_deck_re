namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildFeaturesInfoPopUp : BaseWindow, IGuildWindow
{
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x118
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text commingSoonText; //Field offset: 0x128
	[SerializeField]
	[Space]
	private GuildFeaturesInfoBlock[] infoBlocks; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GuildBossPanel guildBossPanel; //Field offset: 0x138
	private IFeatureGuilds _featureGuilds; //Field offset: 0x140
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x148
	private readonly string localizeFormat; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildFeaturesInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnJoinLeaveGuild() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupText(string localizeKey, TMP_Text text) { }

}

