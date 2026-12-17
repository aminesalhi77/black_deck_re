namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarResultPanel : PoolElement
{
	private const string ResultPopUpLocKey = "PopUps.Guilds.GuildWar.ResultPopUp."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private DownloadImage leagueImage; //Field offset: 0x50
	[SerializeField]
	private TMP_Text leagueText; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text warDateText; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TMP_Text stateText; //Field offset: 0x68
	[SerializeField]
	private GameObject drawState; //Field offset: 0x70
	[SerializeField]
	private GameObject defeatState; //Field offset: 0x78
	[SerializeField]
	private GameObject victoryState; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GuildWarPointsBar pointsBar; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GuildWarResultLootPanel lootPanel; //Field offset: 0x90
	[SerializeField]
	[Space]
	private float baseRectHeight; //Field offset: 0x98
	[SerializeField]
	private bool isCalculateHeight; //Field offset: 0x9C
	private IFeatureGuilds _featureGuilds; //Field offset: 0xA0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xA8
	private string _enemyGuildId; //Field offset: 0xB0

	public GuildWarResultPanel() { }

	public virtual void OnCreate() { }

	public void OnLeftGuildIconTap() { }

	public void OnRightGuildIconTap() { }

	public virtual void ResetElement() { }

	public void Setup(IGuildWarDayliReward rewardData) { }

}

