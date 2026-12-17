namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildWarChampion
{
	[JsonProperty("champion_id")]
	private string championId; //Field offset: 0x10
	[JsonProperty("user_id")]
	private string userId; //Field offset: 0x18
	[JsonProperty("guild_id")]
	private string guildId; //Field offset: 0x20
	[JsonProperty("war_id")]
	private string warId; //Field offset: 0x28
	[JsonProperty("user_meta")]
	private string userMeta; //Field offset: 0x30
	[JsonProperty("attacks")]
	private int attacks; //Field offset: 0x38
	[JsonProperty("active")]
	private bool active; //Field offset: 0x3C
	[JsonProperty("position_0")]
	private int position0; //Field offset: 0x40
	[JsonProperty("position_1")]
	private int position1; //Field offset: 0x44
	[JsonProperty("position_2")]
	private int position2; //Field offset: 0x48
	[JsonProperty("position_god_0")]
	private int positionGod0; //Field offset: 0x4C
	[JsonProperty("defend_deck_id_0")]
	private string defendDeckId0; //Field offset: 0x50
	[JsonProperty("defend_deck_id_1")]
	private string defendDeckId1; //Field offset: 0x58
	[JsonProperty("defend_deck_id_2")]
	private string defendDeckId2; //Field offset: 0x60
	[JsonProperty("defend_god_deck_id_0")]
	private string defendGodDeckId0; //Field offset: 0x68
	[JsonProperty("attack_deck_id_0")]
	private string attackDeckId0; //Field offset: 0x70
	[JsonProperty("attack_deck_id_1")]
	private string attackDeckId1; //Field offset: 0x78
	[JsonProperty("attack_deck_id_2")]
	private string attackDeckId2; //Field offset: 0x80
	[JsonProperty("attack_god_deck_id_0")]
	private string attackGodDeckId0; //Field offset: 0x88
	[JsonProperty("attack_god_deck_id_1")]
	private string attackGodDeckId1; //Field offset: 0x90
	[JsonProperty("attack_god_deck_id_2")]
	private string attackGodDeckId2; //Field offset: 0x98
	[JsonIgnore]
	private NetworkUserInfo _userInfo; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly bool <IsFake>k__BackingField; //Field offset: 0xA8

	[JsonIgnore]
	public bool Active
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int ActivePositionsAmount
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public string AttackDeckId0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string AttackDeckId1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string AttackDeckId2
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string AttackGodDeckId0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string AttackGodDeckId1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string AttackGodDeckId2
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Attacks
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string ChampionId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string DefendDeckId0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string DefendDeckId1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string DefendDeckId2
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string DefendGodDeckId0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string GuildId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsFake
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Position0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Position1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Position2
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int PositionGod0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Slot0
	{
		 get { } //Length: 40
	}

	[JsonIgnore]
	public int Slot1
	{
		 get { } //Length: 40
	}

	[JsonIgnore]
	public int Slot2
	{
		 get { } //Length: 40
	}

	[JsonIgnore]
	public int SlotGod0
	{
		 get { } //Length: 40
	}

	[JsonIgnore]
	public string UserId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkUserInfo UserInfo
	{
		 get { } //Length: 312
	}

	[JsonIgnore]
	public string WarId
	{
		 get { } //Length: 44
	}

	[JsonIgnore]
	public GuildWarPosition WarPosition0
	{
		 get { } //Length: 32
	}

	[JsonIgnore]
	public GuildWarPosition WarPosition1
	{
		 get { } //Length: 32
	}

	[JsonIgnore]
	public GuildWarPosition WarPosition2
	{
		 get { } //Length: 32
	}

	[JsonIgnore]
	public GuildWarPosition WarPositionGod0
	{
		 get { } //Length: 32
	}

	public NetworkGuildWarChampion(NetworkGuildWarChampion other) { }

	public NetworkGuildWarChampion(string userId, string guildId, NetworkUserInfo userInfo, bool isFake) { }

	[JsonConstructor]
	public NetworkGuildWarChampion() { }

	public virtual bool Equals(object obj) { }

	public bool get_Active() { }

	public int get_ActivePositionsAmount() { }

	public string get_AttackDeckId0() { }

	public string get_AttackDeckId1() { }

	public string get_AttackDeckId2() { }

	public string get_AttackGodDeckId0() { }

	public string get_AttackGodDeckId1() { }

	public string get_AttackGodDeckId2() { }

	public int get_Attacks() { }

	public string get_ChampionId() { }

	public string get_DefendDeckId0() { }

	public string get_DefendDeckId1() { }

	public string get_DefendDeckId2() { }

	public string get_DefendGodDeckId0() { }

	public string get_GuildId() { }

	[CompilerGenerated]
	public bool get_IsFake() { }

	public int get_Position0() { }

	public int get_Position1() { }

	public int get_Position2() { }

	public int get_PositionGod0() { }

	public int get_Slot0() { }

	public int get_Slot1() { }

	public int get_Slot2() { }

	public int get_SlotGod0() { }

	public string get_UserId() { }

	public NetworkUserInfo get_UserInfo() { }

	public string get_WarId() { }

	public GuildWarPosition get_WarPosition0() { }

	public GuildWarPosition get_WarPosition1() { }

	public GuildWarPosition get_WarPosition2() { }

	public GuildWarPosition get_WarPositionGod0() { }

	public string GetDeckId(int index, bool isAttack, bool isGods) { }

	public int GetDeckPanelIndex(string deckId, bool isAttack) { }

	public void UpdateChampion(NetworkGuildWarChampion other) { }

}

