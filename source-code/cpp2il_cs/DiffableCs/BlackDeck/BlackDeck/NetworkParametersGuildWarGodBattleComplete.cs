namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkParametersGuildWarGodBattleComplete : NetworkParametersBase
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction; //Field offset: 0x88
	[JsonProperty("defend_deck_id")]
	public string DefendDeckId; //Field offset: 0x90
	[JsonProperty("points_all")]
	public int PointsAll; //Field offset: 0x98
	[JsonProperty("altar_damage_received")]
	public int AltarDamageReceived; //Field offset: 0x9C

	public NetworkParametersGuildWarGodBattleComplete() { }

}

