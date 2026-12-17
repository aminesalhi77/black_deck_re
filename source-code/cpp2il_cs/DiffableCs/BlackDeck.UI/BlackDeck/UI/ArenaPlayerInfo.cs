namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaPlayerInfo : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		[Nullable(0)]
		public IDataModelArenaPlayer player; //Field offset: 0x10

		public <>c__DisplayClass50_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(NetworkUserInfo u) { }

		[NullableContext(0)]
		internal bool <Setup>b__1(IConfigArenaLeague l) { }

	}

	[SerializeField]
	private ArenaPlayerInfoMode mode; //Field offset: 0x30
	[SerializeField]
	private GameObject partPosition; //Field offset: 0x38
	[SerializeField]
	private GameObject partLog; //Field offset: 0x40
	[SerializeField]
	private GameObject partLeague; //Field offset: 0x48
	[SerializeField]
	private GameObject partDeltaCups; //Field offset: 0x50
	[SerializeField]
	private GameObject partCups; //Field offset: 0x58
	[SerializeField]
	private GameObject partPower; //Field offset: 0x60
	[SerializeField]
	private GameObject partGuild; //Field offset: 0x68
	[SerializeField]
	private GameObject partResult; //Field offset: 0x70
	[SerializeField]
	private GameObject partRank; //Field offset: 0x78
	[SerializeField]
	private GameObject onlineTextState; //Field offset: 0x80
	[SerializeField]
	private TMP_Text playerName; //Field offset: 0x88
	[SerializeField]
	private EffectGradientText playerNameGoldenEffect; //Field offset: 0x90
	[SerializeField]
	private TMP_Text onlineText; //Field offset: 0x98
	[SerializeField]
	private TMP_Text playerRank; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text[] playerCountCups; //Field offset: 0xA8
	[SerializeField]
	private TMP_Text[] playerCountPower; //Field offset: 0xB0
	[SerializeField]
	private DownloadImage playerIcon; //Field offset: 0xB8
	[SerializeField]
	private ArenaLeagueIcon playerLeagueInfo; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text playerResult; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text deltaCupsText; //Field offset: 0xD0
	[SerializeField]
	private PositionIcon playerPosition; //Field offset: 0xD8
	[SerializeField]
	private GuildIconName guildIconName; //Field offset: 0xE0
	[SerializeField]
	private GameObject[] playerResultGo; //Field offset: 0xE8
	private bool _isInitMode; //Field offset: 0xF0
	private bool _isNotNullGuildIconName; //Field offset: 0xF1
	private readonly GuildInfoUpdater _guildInfoUpdater; //Field offset: 0xF8
	[CompilerGenerated]
	private BigNumber <DeckPower>k__BackingField; //Field offset: 0x100

	public private BigNumber DeckPower
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 20
	}

	private bool HasBattle
	{
		private get { } //Length: 16
	}

	private bool HasCups
	{
		private get { } //Length: 36
	}

	private bool HasGuild
	{
		private get { } //Length: 40
	}

	private bool HasLeague
	{
		private get { } //Length: 28
	}

	private bool HasLog
	{
		private get { } //Length: 20
	}

	private bool HasPosition
	{
		private get { } //Length: 20
	}

	private bool HasPower
	{
		private get { } //Length: 36
	}

	private bool HasRank
	{
		private get { } //Length: 36
	}

	private bool HasResult
	{
		private get { } //Length: 20
	}

	public ArenaPlayerInfo() { }

	[CompilerGenerated]
	public BigNumber get_DeckPower() { }

	private bool get_HasBattle() { }

	private bool get_HasCups() { }

	private bool get_HasGuild() { }

	private bool get_HasLeague() { }

	private bool get_HasLog() { }

	private bool get_HasPosition() { }

	private bool get_HasPower() { }

	private bool get_HasRank() { }

	private bool get_HasResult() { }

	private string GetOnlineStatus(IDataModelArenaPlayer player) { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_DeckPower(BigNumber value) { }

	private void SetMode(ArenaPlayerInfoMode newMode) { }

	public void Setup(ArenaPlayerInfoMode newMode, IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, int result, bool attack, int position = 0, bool isPlayer = false, bool isShowOnlineStatus = false) { }

	private void UpdateGuild() { }

}

