namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarTopWarriorPlayerInfo : PoolElement
{
	private const string INFO_LOCALIZE_KEY = "Info.Guilds.GuildWar.TopWarriorsPopUp."; //Field offset: 0x0
	[SerializeField]
	private PositionIcon positionIcon; //Field offset: 0x50
	[SerializeField]
	private UserIcon icon; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text nameText; //Field offset: 0x60
	[SerializeField]
	private EffectGradientText userNameEffect; //Field offset: 0x68
	[SerializeField]
	private TMP_Text deckpowerText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text deckpowerIconText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text damageText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private RectTransform deckpowerPanelRect; //Field offset: 0x88
	[SerializeField]
	private RectTransform damagePanelRect; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject highlightState; //Field offset: 0x98
	private IFeatureGuilds _featureGuilds; //Field offset: 0xA0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xA8
	private IFeatureArena _featureArena; //Field offset: 0xB0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xB8
	private NetworkGuildWarChampion _champion; //Field offset: 0xC0
	private bool _isAttack; //Field offset: 0xC8

	public GuildWarTopWarriorPlayerInfo() { }

	public virtual void OnCreate() { }

	public void OnDamageTap() { }

	public void OnDeckpowerTap() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkGuildWarChampion champion, bool isAttack, BigNumber dp, int damage, int index) { }

	private void ShowInfoPopUp(string locKey, RectTransform rect) { }

}

