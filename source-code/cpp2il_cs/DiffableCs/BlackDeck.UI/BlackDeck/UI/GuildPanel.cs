namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildPanel : PoolElement, ILoadingScrollView
{
	[SerializeField]
	private GameObject normalState; //Field offset: 0x50
	[SerializeField]
	private GameObject loadingState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup loadingCanvasGroup; //Field offset: 0x60
	[SerializeField]
	private GuildIcon icon; //Field offset: 0x68
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text deckPowerText; //Field offset: 0x80
	[SerializeField]
	private GameObject openState; //Field offset: 0x88
	[SerializeField]
	private GameObject privateState; //Field offset: 0x90
	[SerializeField]
	private GameObject simpleState; //Field offset: 0x98
	[SerializeField]
	private GameObject actionPanelState; //Field offset: 0xA0
	[SerializeField]
	private GameObject expelButtonState; //Field offset: 0xA8
	[SerializeField]
	private GameObject demoteButtonState; //Field offset: 0xB0
	[SerializeField]
	private GameObject transferLeadershipButtonState; //Field offset: 0xB8
	[SerializeField]
	private GameObject promoteButtonState; //Field offset: 0xC0
	[SerializeField]
	private int nameTextMaxSymbols; //Field offset: 0xC8
	private IFeatureGuilds _featureGuilds; //Field offset: 0xD0
	private IFeatureArena _featureArena; //Field offset: 0xD8
	private NetworkUserInfo _myPlayerInfo; //Field offset: 0xE0
	private Nullable<Boolean> _isLoading; //Field offset: 0xE8
	private NetworkGuildInfo _guildInfo; //Field offset: 0xF0
	private IDataModelArenaPlayer _arenaPlayerInfo; //Field offset: 0xF8
	private NetworkUserInfo _userInfo; //Field offset: 0x100
	private bool _isUserActions; //Field offset: 0x108
	private bool _isDemote; //Field offset: 0x109
	private bool _isPromote; //Field offset: 0x10A
	private bool _isExpel; //Field offset: 0x10B
	private bool _isTransferLeadership; //Field offset: 0x10C
	private Action _onLoadingStart; //Field offset: 0x110

	public override bool IsLoadingNext
	{
		 get { } //Length: 108
	}

	public override bool IsLoadingPrev
	{
		 get { } //Length: 104
	}

	public GuildPanel() { }

	public override bool get_IsLoadingNext() { }

	public override bool get_IsLoadingPrev() { }

	public float GetLoadingHeight() { }

	public override void LoadingStart() { }

	public virtual void OnCreate() { }

	public void OnDemoteExpelTap() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnPromoteTransferLeadershipTap() { }

	public void OnTap() { }

	private void RefreshGuild(NetworkGuildInfo guildInfo) { }

	public virtual void ResetElement() { }

	public void Setup(NetworkGuildInfo guildInfo, IDataModelArenaPlayer arenaPlayerInfo = null, Nullable<Boolean> isLoading = null) { }

}

