namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildWarReward : IConfigGuildWarReward
{
	[FromCsv("$Rewards")]
	[JsonProperty("reward")]
	[SerializeField]
	internal GuildWarReward reward; //Field offset: 0x10
	[FromCsv("League")]
	[JsonProperty("league")]
	[SerializeField]
	internal GuildWarLeague league; //Field offset: 0x14
	[FromCsv("MinPosition")]
	[JsonProperty("minPosition")]
	[SerializeField]
	internal int minPosition; //Field offset: 0x18
	[FromCsv("MaxPosition")]
	[JsonProperty("maxPosition")]
	[SerializeField]
	internal int maxPosition; //Field offset: 0x1C
	[JsonProperty("loot")]
	[SerializeField]
	internal List<DataLootConfig> loot; //Field offset: 0x20

	[JsonIgnore]
	public override GuildWarLeague League
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MaxPosition
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MinPosition
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override GuildWarReward Reward
	{
		 get { } //Length: 8
	}

	public ConfigGuildWarReward() { }

	public override GuildWarLeague get_League() { }

	public override IReadOnlyList<IDataLootConfig> get_Loot() { }

	public override int get_MaxPosition() { }

	public override int get_MinPosition() { }

	public override GuildWarReward get_Reward() { }

}

