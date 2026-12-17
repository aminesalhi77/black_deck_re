namespace BlackDeck;

public sealed class NetworkResultGuildWarGodBattleResult : NetworkBackendResult
{
	[JsonProperty("guild_war_action")]
	[Nullable(1)]
	public NetworkGuildWarAction GuildWarAction; //Field offset: 0x48
	[JsonProperty("attack_points")]
	public int AttackPoints; //Field offset: 0x50
	[JsonProperty("altar_total_damage")]
	public int AltarTotalDamage; //Field offset: 0x54

	public NetworkResultGuildWarGodBattleResult() { }

}

