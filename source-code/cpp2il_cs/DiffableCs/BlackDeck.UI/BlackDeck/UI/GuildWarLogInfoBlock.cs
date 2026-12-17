namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLogInfoBlock : BaseElement
{
	private const string LeftDpFormat = "<color=#ffd1d1>{0}"; //Field offset: 0x0
	[SerializeField]
	private GameObject userState; //Field offset: 0x30
	[SerializeField]
	private UserIcon userIcon; //Field offset: 0x38
	[SerializeField]
	private TMP_Text userNameText; //Field offset: 0x40
	[SerializeField]
	private EffectGradientText userNameEffect; //Field offset: 0x48
	[SerializeField]
	[Space]
	private TMP_Text userDpText; //Field offset: 0x50
	[SerializeField]
	private GameObject userDpPanel; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text altarHealthText; //Field offset: 0x60
	[SerializeField]
	private GameObject altarHealthPanel; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject emptyState; //Field offset: 0x70
	private IFeatureGuilds _featureGuilds; //Field offset: 0x78
	private NetworkGuildWarChampion _champion; //Field offset: 0x80
	private string _deckId; //Field offset: 0x88
	private bool _isAttackDeck; //Field offset: 0x90

	public GuildWarLogInfoBlock() { }

	public virtual void OnCreate() { }

	public void OnUserIconTap() { }

	public virtual void ResetElement() { }

	public void SetupAttackerUser(NetworkGuildWarAction action) { }

	public void SetupDefenderUser(NetworkGuildWarAction action) { }

	public void SetupEmpty() { }

	private void SetupUserPanel() { }

}

