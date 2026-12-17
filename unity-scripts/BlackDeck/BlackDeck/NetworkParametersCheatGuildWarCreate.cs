using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersCheatGuildWarCreate : NetworkParametersBase
{
	[JsonProperty("enemy_guild_id")]
	public string enemyGuildId;

	[JsonProperty("is_activate_champions")]
	public bool isActivateChampions;

	[JsonProperty("is_setup_position")]
	public bool isSetupPosition;

	[JsonProperty("date_start")]
	public long dateStart;
}
