namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildIcon : BaseElement
{
	private const string NameIconPrefixBack = "Guild_banner_back_"; //Field offset: 0x0
	private const string NameIconPrefixFront = "Guild_banner_front_"; //Field offset: 0x0
	private const string NameIconNoGuildBack = "Guild_banner_back_no_guild"; //Field offset: 0x0
	[SerializeField]
	private DownloadImage iconBack; //Field offset: 0x30
	[SerializeField]
	private DownloadImage iconFront; //Field offset: 0x38
	[SerializeField]
	private GameObject iconFrontState; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text levelText; //Field offset: 0x48
	[SerializeField]
	private GameObject levelState; //Field offset: 0x50
	[SerializeField]
	[Space]
	private DownloadImage leagueIcon; //Field offset: 0x58
	[SerializeField]
	private GameObject leagueState; //Field offset: 0x60

	public GuildIcon() { }

	public virtual void ResetElement() { }

	[NullableContext(2)]
	public override void Setup(NetworkGuildInfo guildInfo, bool isHideLevel = false, bool isHideLeague = true) { }

	public void Setup(int back, int front) { }

}

