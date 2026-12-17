namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarLeagueChangedPopUp : BaseWindowWithData<GuildWarLeagueChangedWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	[Space]
	private DownloadImage leagueImage; //Field offset: 0x128
	[SerializeField]
	private TMP_Text leagueName; //Field offset: 0x130
	[SerializeField]
	[Space]
	private ParticlePlay particlePlay; //Field offset: 0x138
	[SerializeField]
	private ParticleSystem[] particles; //Field offset: 0x140
	[SerializeField]
	[Space]
	private Color _bronzeColor; //Field offset: 0x148
	[SerializeField]
	private Color _silverColor; //Field offset: 0x158
	[SerializeField]
	private Color _goldColor; //Field offset: 0x168
	[SerializeField]
	private Color _crystalColor; //Field offset: 0x178
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x188

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarLeagueChangedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupParticles() { }

}

