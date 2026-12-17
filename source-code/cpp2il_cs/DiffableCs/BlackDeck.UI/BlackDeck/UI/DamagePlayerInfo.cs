namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DamagePlayerInfo : PoolElement
{
	[SerializeField]
	private PositionIcon positionIcon; //Field offset: 0x50
	[SerializeField]
	private UserIcon icon; //Field offset: 0x58
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text damageText; //Field offset: 0x70
	[SerializeField]
	private GameObject highlightState; //Field offset: 0x78
	[SerializeField]
	private EffectGradientText nameGoldEffect; //Field offset: 0x80
	private IFeatureGuilds _featureGuilds; //Field offset: 0x88
	private IFeatureArena _featureArena; //Field offset: 0x90
	private NetworkUserInfo _playerInfo; //Field offset: 0x98

	public DamagePlayerInfo() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkUserInfo playerInfo, UserDamageInfo damageInfo, int index) { }

}

