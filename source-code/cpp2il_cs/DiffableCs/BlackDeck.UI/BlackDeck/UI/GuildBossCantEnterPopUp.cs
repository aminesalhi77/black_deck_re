namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossCantEnterPopUp : BaseWindowWithData<GuildBossCantEnterWindowData>, IGuildWindow
{
	private const string _localizeCantEnterKey = "PopUps.Guilds.GuildBoss.CantEnterPopUp."; //Field offset: 0x0
	private const string _localizePickAnotherCardsKey = "PopUps.Guilds.GuildBoss.PickAnotherCardsPopUp."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject guildBossImageState; //Field offset: 0x138
	[SerializeField]
	private GameObject alreadyAttackedImageState; //Field offset: 0x140
	[SerializeField]
	private GameObject particleState; //Field offset: 0x148
	[SerializeField]
	[Space]
	private TimerBarUI timerBar; //Field offset: 0x150
	private IConfigGuildBoss _bossConfig; //Field offset: 0x158
	private IFeatureGuilds _featureGuilds; //Field offset: 0x160
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x168
	private IFeatureTimer _featureTimer; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossCantEnterPopUp() { }

	private void CheckBoss() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	private void OnGuildBossesChanged() { }

	private void OnGuildBossesStateChanged() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	protected virtual void ResetWindow() { }

}

