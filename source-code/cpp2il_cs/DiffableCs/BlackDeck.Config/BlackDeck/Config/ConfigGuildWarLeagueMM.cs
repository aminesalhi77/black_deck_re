namespace BlackDeck.Config;

public class ConfigGuildWarLeagueMM
{
	[FromCsv("$GuildWarLeagueMM")]
	[JsonProperty("league")]
	[SerializeField]
	internal GuildWarLeague league; //Field offset: 0x10
	[FromCsv("Day")]
	[JsonProperty("day")]
	[SerializeField]
	internal int day; //Field offset: 0x14
	[FromCsv("Place1")]
	[JsonProperty("place1")]
	[SerializeField]
	internal int place1; //Field offset: 0x18
	[FromCsv("Place2")]
	[JsonProperty("place2")]
	[SerializeField]
	internal int place2; //Field offset: 0x1C

	public ConfigGuildWarLeagueMM() { }

}

