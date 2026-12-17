namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLogPanel : PoolElement
{
	private const string CaptureOffenceFormat = " <sprite name=Skull_gw> <color=#88ff78>+{0}"; //Field offset: 0x0
	private const string LogPanelLocKey = "PopUps.Guilds.GuildWar.LogPopUp.LogPanel."; //Field offset: 0x0
	private const string DefeatLocKey = "PopUps.Guilds.GuildWar.LogPopUp.LogPanel.Defeat"; //Field offset: 0x0
	private const string VictoryLocKey = "PopUps.Guilds.GuildWar.LogPopUp.LogPanel.Victory"; //Field offset: 0x0
	private const string TimeAndPositionFormat = "<color=#c4c4c4>{0} -</color> {1} {2}"; //Field offset: 0x0
	private const string NonePointsFormat = "<sprite name=Skull_gw> +{0}"; //Field offset: 0x0
	private const string CaptureDefenceFormat = " <sprite name=Skull_gw> <color=#ff878b>+{0}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text timeAndPositionText; //Field offset: 0x50
	[SerializeField]
	[Space]
	private TMP_Text resultText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text resultPointsText; //Field offset: 0x60
	[SerializeField]
	[Space]
	private Image resultWinImage; //Field offset: 0x68
	[SerializeField]
	private Image resultLoseImage; //Field offset: 0x70
	[SerializeField]
	[Space]
	private GameObject captureBlockState; //Field offset: 0x78
	[SerializeField]
	private TMP_Text capturePointsText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GuildWarLogInfoBlock leftLogBlock; //Field offset: 0x88
	[SerializeField]
	private GuildWarLogInfoBlock rightLogBlock; //Field offset: 0x90
	private IFeatureTimer _featureTimer; //Field offset: 0x98
	private IFeatureGuilds _featureGuilds; //Field offset: 0xA0
	private IFeatureGuildWar _featureGuildsWar; //Field offset: 0xA8

	public GuildWarLogPanel() { }

	private string GetTimeAgoString(TimeSpan passedTime) { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(GuildWarLogPopUpDynamicController controller) { }

}

