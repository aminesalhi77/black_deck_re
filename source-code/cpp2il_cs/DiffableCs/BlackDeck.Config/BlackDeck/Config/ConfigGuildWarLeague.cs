namespace BlackDeck.Config;

public class ConfigGuildWarLeague : IConfigGuildWarLeague
{
	[FromCsv("$GuildWarLeague")]
	[JsonProperty("league")]
	[SerializeField]
	internal GuildWarLeague league; //Field offset: 0x10
	[FromCsv("GuildCount")]
	[JsonProperty("guildCount")]
	[SerializeField]
	internal int guildCount; //Field offset: 0x14
	[FromCsv("PromotionCount")]
	[JsonProperty("promotionCount")]
	[SerializeField]
	internal int promotionCount; //Field offset: 0x18
	[FromCsv("DemotionCount")]
	[JsonProperty("demotionCount")]
	[SerializeField]
	internal int demotionCount; //Field offset: 0x1C
	[FromCsv("PointsMultiplier")]
	[JsonProperty("pointsMultiplier")]
	[SerializeField]
	internal int pointsMultiplier; //Field offset: 0x20

	[JsonIgnore]
	public override int DemotionCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int GuildCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override GuildWarLeague League
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int PointsMultiplier
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int PromotionCount
	{
		 get { } //Length: 8
	}

	public ConfigGuildWarLeague() { }

	public override int get_DemotionCount() { }

	public override int get_GuildCount() { }

	public override GuildWarLeague get_League() { }

	public override int get_PointsMultiplier() { }

	public override int get_PromotionCount() { }

}

