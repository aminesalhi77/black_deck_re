namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersGuildWarBattleBegan : NetworkParametersBase
{
	[JsonProperty("war_type")]
	public int WarType; //Field offset: 0x88
	[JsonProperty("war_id")]
	public string WarId; //Field offset: 0x90
	[JsonProperty("user_id_0")]
	public string UserIdAttacker; //Field offset: 0x98
	[JsonProperty("user_id_1")]
	public string UserIdDefender; //Field offset: 0xA0
	[JsonProperty("user_deck_id_0")]
	public string UserDeckIdAttacker; //Field offset: 0xA8
	[JsonProperty("user_deck_id_1")]
	public string UserDeckIdDefender; //Field offset: 0xB0
	[JsonProperty("user_dp_0")]
	public int UserDpAttacker; //Field offset: 0xB8
	[JsonProperty("user_dp_1")]
	public int UserDpDefender; //Field offset: 0xBC
	[JsonProperty("position")]
	public int Position; //Field offset: 0xC0
	[JsonProperty("attack_guild_id")]
	public string AttackGuildId; //Field offset: 0xC8
	[JsonProperty("attack_cooldown")]
	public int AttackCooldown; //Field offset: 0xD0
	[JsonProperty("user_dp_battle_start_1")]
	public int BattleStartDpDefender; //Field offset: 0xD4
	[JsonProperty("user_altar_hp_1")]
	public int UserAltarHpDefender; //Field offset: 0xD8
	[JsonProperty("user_altar_hp_battle_start_1")]
	public int BattleStartAltarHpDefender; //Field offset: 0xDC

	public NetworkParametersGuildWarBattleBegan() { }

}

