namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLeaderboardPanel : PoolElement
{
	[SerializeField]
	[Space]
	private Image effectImage; //Field offset: 0x50
	[SerializeField]
	[Space]
	private GuildWarLeaderboardPanelEffect[] effectsData; //Field offset: 0x58
	[SerializeField]
	[Space]
	private DownloadImage leagueImage; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TMP_Text leagueNameText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text guildsCountText; //Field offset: 0x70
	[SerializeField]
	[Space]
	private Image arrowTopImage; //Field offset: 0x78
	[SerializeField]
	private Image arrowDownImage; //Field offset: 0x80
	[SerializeField]
	[Space]
	private float baseSizeY; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GuildWarLeaderboardWindowDynamicGrid dynamicGrid; //Field offset: 0x90
	[SerializeField]
	[Space]
	private RectTransform content; //Field offset: 0x98
	[SerializeField]
	private float itemSizeY; //Field offset: 0xA0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xA8
	private IConfigGuildWar _guildWarConfig; //Field offset: 0xB0
	private GuildWarLeague _league; //Field offset: 0xB8
	private bool _isExpandState; //Field offset: 0xBC
	private Dictionary<GuildWarLeague, Color> _effectDictCache; //Field offset: 0xC0
	private readonly List<GuildWarLeaderboardWindowDynamicController> _dynamicControllers; //Field offset: 0xC8
	private readonly string _guildCountFormat; //Field offset: 0xD0

	public GuildWarLeaderboardPanel() { }

	public virtual void OnCreate() { }

	public void OnPanelClick() { }

	public void OnRewardsButtonClick() { }

	private void RefreshArrows() { }

	public virtual void ResetElement() { }

	public void Setup(GuildWarLeague league, IEnumerable<NetworkGuildWarLeaderboard> leaderboard, RectTransform viewport, bool isCurrentWeek) { }

	private void UpdateSize() { }

}

