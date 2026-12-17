namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLeagueInfo : BaseElement
{
	[SerializeField]
	private DownloadImage leagueIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text leagueNameText; //Field offset: 0x38
	[SerializeField]
	private GameObject arrowUp; //Field offset: 0x40
	[SerializeField]
	private GameObject arrowDown; //Field offset: 0x48
	[SerializeField]
	private GameObject equal; //Field offset: 0x50
	[SerializeField]
	private TMP_Text leaguePositionText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text totalPointsText; //Field offset: 0x60
	[SerializeField]
	[Space]
	private ParticlePlay particlePlay; //Field offset: 0x68
	[SerializeField]
	private List<LeagueColor> leagueColors; //Field offset: 0x70
	private readonly Dictionary<GuildWarLeague, Color> _leagueColors; //Field offset: 0x78
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x80

	public GuildWarLeagueInfo() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(GuildWarLeague league, bool isLeagueUp, bool isLeagueDown, bool isLeagueStay, int leaguePosition, int totalPoints) { }

}

