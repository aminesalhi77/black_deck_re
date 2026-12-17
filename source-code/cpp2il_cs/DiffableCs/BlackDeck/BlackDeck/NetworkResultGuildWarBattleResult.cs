namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkResultGuildWarBattleResult : NetworkBackendResult
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction; //Field offset: 0x48
	[JsonProperty("dead_cards")]
	public List<String> DeadCards; //Field offset: 0x50
	[JsonProperty("unit_points")]
	public int UnitPoints; //Field offset: 0x58

	public NetworkResultGuildWarBattleResult() { }

}

