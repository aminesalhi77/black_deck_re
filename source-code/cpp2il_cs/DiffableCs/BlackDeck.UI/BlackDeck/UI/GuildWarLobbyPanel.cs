namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLobbyPanel : BaseElement
{
	[SerializeField]
	private GameObject activeState; //Field offset: 0x30
	[SerializeField]
	private GameObject lockState; //Field offset: 0x38
	[SerializeField]
	private RectTransform rootTrasform; //Field offset: 0x40
	[SerializeField]
	private TimerBarUI timerBarUI; //Field offset: 0x48
	[SerializeField]
	[Space]
	private RectTransform nameTextRect; //Field offset: 0x50
	[SerializeField]
	[Space]
	private GameObject notEnoughChampionsPanel; //Field offset: 0x58
	[SerializeField]
	private TMP_Text notEnoughChampionsText; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject pointsPanel; //Field offset: 0x68
	[SerializeField]
	private GuildWarPointsBar pointsBar; //Field offset: 0x70
	[SerializeField]
	[Space]
	private GameObject guildWarImage; //Field offset: 0x78
	[SerializeField]
	[Space]
	private GameObject leaguePanel; //Field offset: 0x80
	[SerializeField]
	private DownloadImage leagueImage; //Field offset: 0x88
	[SerializeField]
	private GameObject leaguePositionPanel; //Field offset: 0x90
	[SerializeField]
	private TMP_Text leaguePositionText; //Field offset: 0x98
	private IFeatureTimer _featureTimer; //Field offset: 0xA0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xA8
	private IFeatureGuilds _featureGuilds; //Field offset: 0xB0
	private DisabledState _disabledState; //Field offset: 0xB8
	private readonly int _leftMinutesWarForShowPanel; //Field offset: 0xC0
	private string _localizeKey; //Field offset: 0xC8
	private string _leagueUpPositionFormat; //Field offset: 0xD0
	private string _leagueStayPositionFormat; //Field offset: 0xD8
	private string _leagueDownPositionFormat; //Field offset: 0xE0
	private float _nameRectPosY; //Field offset: 0xE8

	public GuildWarLobbyPanel() { }

	public virtual void OnCreate() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	private void OnGuildWarsChanged() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void UpdateInfo() { }

}

