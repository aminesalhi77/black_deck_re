namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildPlayerInfo : PoolElement
{
	[SerializeField]
	private PositionIcon positionIcon; //Field offset: 0x50
	[SerializeField]
	private UserIcon icon; //Field offset: 0x58
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text roleText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text deckPowerText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text arenaCupsText; //Field offset: 0x78
	[SerializeField]
	private GameObject highlightState; //Field offset: 0x80
	[SerializeField]
	private GuildPlayerOnlineInfo onlineInfo; //Field offset: 0x88
	[SerializeField]
	private EffectGradientText nameGoldEffect; //Field offset: 0x90
	private IFeatureGuilds _featureGuilds; //Field offset: 0x98
	private IFeatureArena _featureArena; //Field offset: 0xA0
	private NetworkGuildInfo _guildInfo; //Field offset: 0xA8
	private NetworkUserInfo _playerInfo; //Field offset: 0xB0

	public GuildPlayerInfo() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkGuildInfo guildInfo, NetworkUserInfo playerInfo, int index) { }

}

