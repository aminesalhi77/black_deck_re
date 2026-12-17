using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildWarBattleBegan : NetworkParametersBase
{
	[JsonProperty("war_type")]
	public int WarType;

	[JsonProperty("war_id")]
	public string WarId;

	[JsonProperty("user_id_0")]
	public string UserIdAttacker;

	[JsonProperty("user_id_1")]
	public string UserIdDefender;

	[JsonProperty("user_deck_id_0")]
	public string UserDeckIdAttacker;

	[JsonProperty("user_deck_id_1")]
	public string UserDeckIdDefender;

	[JsonProperty("user_dp_0")]
	public int UserDpAttacker;

	[JsonProperty("user_dp_1")]
	public int UserDpDefender;

	[JsonProperty("position")]
	public int Position;

	[JsonProperty("attack_guild_id")]
	public string AttackGuildId;

	[JsonProperty("attack_cooldown")]
	public int AttackCooldown;

	[JsonProperty("user_dp_battle_start_1")]
	public int BattleStartDpDefender;

	[JsonProperty("user_altar_hp_1")]
	public int UserAltarHpDefender;

	[JsonProperty("user_altar_hp_battle_start_1")]
	public int BattleStartAltarHpDefender;
}
