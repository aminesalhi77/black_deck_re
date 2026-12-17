namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLeaderboardItem : PoolElement
{
	[SerializeField]
	[Space]
	private PositionIcon positionIcon; //Field offset: 0x50
	[SerializeField]
	[Space]
	private Image upStateImage; //Field offset: 0x58
	[SerializeField]
	private Image downStateImage; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GuildIcon guildcon; //Field offset: 0x68
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x70
	[SerializeField]
	[Space]
	private TMP_Text dpText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text scoreText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private RectTransform dpPanelRect; //Field offset: 0x88
	[SerializeField]
	private RectTransform scorePanelRect; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject highlightState; //Field offset: 0x98
	[SerializeField]
	private int nameTextMaxSymbols; //Field offset: 0xA0
	private IFeatureGuilds _featureGuilds; //Field offset: 0xA8
	private NetworkGuildInfo _guildInfo; //Field offset: 0xB0
	private GuildWarLeague _league; //Field offset: 0xB8
	private bool _isCurrentWeek; //Field offset: 0xBC
	private readonly string InfoLocKey; //Field offset: 0xC0

	public GuildWarLeaderboardItem() { }

	public virtual void OnCreate() { }

	public void OnDeckpowerPanelClick() { }

	public void OnLeaderboardElementClick() { }

	public void OnPositionIconClick() { }

	public void OnScorePanelClick() { }

	public virtual void ResetElement() { }

	public void Setup(GuildWarLeaderboardWindowDynamicController controller) { }

}

