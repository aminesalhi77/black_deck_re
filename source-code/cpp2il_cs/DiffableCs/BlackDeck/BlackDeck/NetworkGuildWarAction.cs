namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildWarAction
{
	[JsonProperty("action_id")]
	private string actionId; //Field offset: 0x10
	[JsonProperty("war_id")]
	private string warId; //Field offset: 0x18
	[JsonProperty("user_id_0")]
	private string userIdAttacker; //Field offset: 0x20
	[JsonProperty("user_id_1")]
	private string userIdDefender; //Field offset: 0x28
	[JsonProperty("user_deck_id_0")]
	private string userDeckIdAttacker; //Field offset: 0x30
	[JsonProperty("user_deck_id_1")]
	private string userDeckIdDefender; //Field offset: 0x38
	[JsonProperty("user_dp_0")]
	private int userDpAttacker; //Field offset: 0x40
	[JsonProperty("user_dp_1")]
	private int userDpDefender; //Field offset: 0x44
	[JsonProperty("position")]
	private int defenderPosition; //Field offset: 0x48
	[JsonProperty("time_began")]
	private long timeBegan; //Field offset: 0x50
	[JsonProperty("user_dp_battle_start_1")]
	private int userDpBattleStartDefender; //Field offset: 0x58
	[JsonProperty("user_dp_result_1")]
	private int userDpResultDefender; //Field offset: 0x5C
	[JsonProperty("user_0_damage")]
	private int userDamageAttacker; //Field offset: 0x60
	[JsonProperty("user_1_damage")]
	private int userDamageDefender; //Field offset: 0x64
	[JsonProperty("attack_points")]
	private int attackPoints; //Field offset: 0x68
	[JsonProperty("attack_guild_id")]
	private string attackGuildId; //Field offset: 0x70
	[JsonProperty("time_complete")]
	private long timeComplete; //Field offset: 0x78
	[JsonProperty("capture")]
	private bool capture; //Field offset: 0x80
	[JsonProperty("capture_bonus")]
	private int captureBonus; //Field offset: 0x84
	[JsonProperty("user_altar_hp_1")]
	private int userAltarHpDefender; //Field offset: 0x88
	[JsonProperty("user_altar_hp_battle_start_1")]
	private int userAltarHpBattleStartDefender; //Field offset: 0x8C
	[JsonProperty("user_altar_hp_result_1")]
	private int userAltarHpResultDefender; //Field offset: 0x90
	[JsonProperty("war_type")]
	private int warType; //Field offset: 0x94
	[JsonIgnore]
	private NetworkGuildWarChampion _defenderChampion; //Field offset: 0x98
	[JsonIgnore]
	private NetworkGuildWarChampion _attackerChampion; //Field offset: 0xA0
	[JsonIgnore]
	private DateTime _timeComplete; //Field offset: 0xA8
	[JsonIgnore]
	private DateTime _timeBegan; //Field offset: 0xB0

	[JsonIgnore]
	public string ActionId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildWarChampion AttackerChampion
	{
		 get { } //Length: 452
	}

	[JsonIgnore]
	public string AttackGuildId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int AttackPoints
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int CaptureBonus
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildWarChampion DefenderChampion
	{
		 get { } //Length: 456
	}

	[JsonIgnore]
	public GuildWarPosition DefenderPosition
	{
		 get { } //Length: 32
	}

	[JsonIgnore]
	public int DefenderPositionRaw
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int DefenderSlot
	{
		 get { } //Length: 40
	}

	[JsonIgnore]
	public bool IsCapture
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public DateTime TimeBegan
	{
		 get { } //Length: 176
	}

	[JsonIgnore]
	public DateTime TimeComplete
	{
		 get { } //Length: 176
	}

	[JsonIgnore]
	public int UserAltarHpBattleStartDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserAltarHpDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserAltarHpResultDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserDamageAttacker
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserDamageDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserDeckIdAttacker
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserDeckIdDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserDpAttacker
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserDpDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserDpResultDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int UserDpStartBattleDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserIdAttacker
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserIdDefender
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string WarId
	{
		 get { } //Length: 8
	}

	public NetworkGuildWarAction(string warId, string userIdAttacker, int attackPoints, int captureBonus, int rawDefenderPosition, string attackGuildId, bool isCapture, int warType) { }

	[JsonConstructor]
	public NetworkGuildWarAction() { }

	public virtual bool Equals(object obj) { }

	public string get_ActionId() { }

	public NetworkGuildWarChampion get_AttackerChampion() { }

	public string get_AttackGuildId() { }

	public int get_AttackPoints() { }

	public int get_CaptureBonus() { }

	public NetworkGuildWarChampion get_DefenderChampion() { }

	public GuildWarPosition get_DefenderPosition() { }

	public int get_DefenderPositionRaw() { }

	public int get_DefenderSlot() { }

	public bool get_IsCapture() { }

	public DateTime get_TimeBegan() { }

	public DateTime get_TimeComplete() { }

	public int get_UserAltarHpBattleStartDefender() { }

	public int get_UserAltarHpDefender() { }

	public int get_UserAltarHpResultDefender() { }

	public int get_UserDamageAttacker() { }

	public int get_UserDamageDefender() { }

	public string get_UserDeckIdAttacker() { }

	public string get_UserDeckIdDefender() { }

	public int get_UserDpAttacker() { }

	public int get_UserDpDefender() { }

	public int get_UserDpResultDefender() { }

	public int get_UserDpStartBattleDefender() { }

	public string get_UserIdAttacker() { }

	public string get_UserIdDefender() { }

	public string get_WarId() { }

	public void UpdateAction(NetworkGuildWarAction other) { }

	public void UpdateAfterBattleComplete(int userDpResultDefender, int userDamageAttacker, int userDamageDefender) { }

	public void UpdateAfterGodBattleComplete(int userDpResultDefender, int userDamageAttacker, int userDamageDefender, int userAltarHpResultDefender) { }

}

