namespace BlackDeck;

public class NetworkParametersCheatGuildWarCreate : NetworkParametersBase
{
	[JsonProperty("enemy_guild_id")]
	[Nullable(1)]
	public string enemyGuildId; //Field offset: 0x88
	[JsonProperty("is_activate_champions")]
	public bool isActivateChampions; //Field offset: 0x90
	[JsonProperty("is_setup_position")]
	public bool isSetupPosition; //Field offset: 0x91
	[JsonProperty("date_start")]
	public long dateStart; //Field offset: 0x98

	public NetworkParametersCheatGuildWarCreate() { }

}

