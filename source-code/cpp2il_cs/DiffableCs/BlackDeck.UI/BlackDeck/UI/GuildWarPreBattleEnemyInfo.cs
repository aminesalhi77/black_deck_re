namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarPreBattleEnemyInfo : BaseElement
{
	[SerializeField]
	private DownloadImage userIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text userName; //Field offset: 0x38
	[SerializeField]
	private EffectGradientText userNameEffect; //Field offset: 0x40
	[SerializeField]
	private TMP_Text userPower; //Field offset: 0x48
	[SerializeField]
	private RectTransform userPowerPanelRect; //Field offset: 0x50
	private IFeatureGuilds _featureGuilds; //Field offset: 0x58
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x60
	private NetworkUserInfo _userInfo; //Field offset: 0x68
	private string _warId; //Field offset: 0x70
	private int _deckIndex; //Field offset: 0x78

	public GuildWarPreBattleEnemyInfo() { }

	public virtual void OnCreate() { }

	public void OnEnemyDeckpowerTap() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkUserInfo userInfo, string warId, int deckIndex, BigNumber currentDP, BigNumber maxDP) { }

	public void Setup(NetworkUserInfo userInfo, string warId, int deckIndex, BigNumber maxDP) { }

	private void Setup(NetworkUserInfo userInfo, string warId, int deckIndex) { }

}

