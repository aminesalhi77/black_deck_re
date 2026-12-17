using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildWarAction
{
	[JsonProperty("action_id")]
	private string actionId;

	[JsonProperty("war_id")]
	private string warId;

	[JsonProperty("user_id_0")]
	private string userIdAttacker;

	[JsonProperty("user_id_1")]
	private string userIdDefender;

	[JsonProperty("user_deck_id_0")]
	private string userDeckIdAttacker;

	[JsonProperty("user_deck_id_1")]
	private string userDeckIdDefender;

	[JsonProperty("user_dp_0")]
	private int userDpAttacker;

	[JsonProperty("user_dp_1")]
	private int userDpDefender;

	[JsonProperty("position")]
	private int defenderPosition;

	[JsonProperty("time_began")]
	private long timeBegan;

	[JsonProperty("user_dp_battle_start_1")]
	private int userDpBattleStartDefender;

	[JsonProperty("user_dp_result_1")]
	private int userDpResultDefender;

	[JsonProperty("user_0_damage")]
	private int userDamageAttacker;

	[JsonProperty("user_1_damage")]
	private int userDamageDefender;

	[JsonProperty("attack_points")]
	private int attackPoints;

	[JsonProperty("attack_guild_id")]
	private string attackGuildId;

	[JsonProperty("time_complete")]
	private long timeComplete;

	[JsonProperty("capture")]
	private bool capture;

	[JsonProperty("capture_bonus")]
	private int captureBonus;

	[JsonProperty("user_altar_hp_1")]
	private int userAltarHpDefender;

	[JsonProperty("user_altar_hp_battle_start_1")]
	private int userAltarHpBattleStartDefender;

	[JsonProperty("user_altar_hp_result_1")]
	private int userAltarHpResultDefender;

	[JsonProperty("war_type")]
	private int warType;

	[JsonIgnore]
	private NetworkGuildWarChampion _defenderChampion;

	[JsonIgnore]
	private NetworkGuildWarChampion _attackerChampion;

	[JsonIgnore]
	private DateTime _timeComplete;

	[JsonIgnore]
	private DateTime _timeBegan;

	[JsonIgnore]
	public string ActionId => null;

	[JsonIgnore]
	public string WarId => null;

	[JsonIgnore]
	public string UserIdAttacker => null;

	[JsonIgnore]
	public string UserIdDefender => null;

	[JsonIgnore]
	public string UserDeckIdAttacker => null;

	[JsonIgnore]
	public string UserDeckIdDefender => null;

	[JsonIgnore]
	public int UserDpAttacker => 0;

	[JsonIgnore]
	public int UserDpDefender => 0;

	[JsonIgnore]
	public int UserDpStartBattleDefender => 0;

	[JsonIgnore]
	public int UserDpResultDefender => 0;

	[JsonIgnore]
	public int UserDamageAttacker => 0;

	[JsonIgnore]
	public int UserDamageDefender => 0;

	[JsonIgnore]
	public int AttackPoints => 0;

	[JsonIgnore]
	public string AttackGuildId => null;

	[JsonIgnore]
	public bool IsCapture => false;

	[JsonIgnore]
	public int CaptureBonus => 0;

	[JsonIgnore]
	public int UserAltarHpDefender => 0;

	[JsonIgnore]
	public int UserAltarHpBattleStartDefender => 0;

	[JsonIgnore]
	public int UserAltarHpResultDefender => 0;

	[JsonIgnore]
	public DateTime TimeComplete => default;

	[JsonIgnore]
	public DateTime TimeBegan => default;

	[JsonIgnore]
	public NetworkGuildWarChampion DefenderChampion => null;

	[JsonIgnore]
	public NetworkGuildWarChampion AttackerChampion => null;

	[JsonIgnore]
	public int DefenderSlot => 0;

	[JsonIgnore]
	public ConfigEnums.GuildWarPosition DefenderPosition => ConfigEnums.GuildWarPosition.None;

	[JsonIgnore]
	public int DefenderPositionRaw => 0;

	[JsonConstructor]
	public NetworkGuildWarAction()
	{
	}

	public NetworkGuildWarAction(string warId, string userIdAttacker, int attackPoints, int captureBonus, int rawDefenderPosition, string attackGuildId, bool isCapture, int warType)
	{
	}

	public void UpdateAfterBattleComplete(int userDpResultDefender, int userDamageAttacker, int userDamageDefender)
	{
	}

	public void UpdateAfterGodBattleComplete(int userDpResultDefender, int userDamageAttacker, int userDamageDefender, int userAltarHpResultDefender)
	{
	}

	public void UpdateAction(NetworkGuildWarAction other)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
