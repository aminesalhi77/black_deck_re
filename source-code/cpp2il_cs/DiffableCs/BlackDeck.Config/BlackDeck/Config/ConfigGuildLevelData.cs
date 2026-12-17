namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildLevelData : IConfigGuildLevelData
{
	[FromCsv("GuildLevel")]
	[SerializeField]
	internal int guildLevel; //Field offset: 0x10
	[FromCsv("Exp")]
	[SerializeField]
	internal int exp; //Field offset: 0x14
	[SerializeField]
	internal List<DataLootConfig> rewards; //Field offset: 0x18

	public override int Exp
	{
		 get { } //Length: 8
	}

	public override int GuildLevel
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> Rewards
	{
		 get { } //Length: 8
	}

	public ConfigGuildLevelData(List<DataLootConfig> rewards) { }

	public override int get_Exp() { }

	public override int get_GuildLevel() { }

	public override IReadOnlyList<IDataLootConfig> get_Rewards() { }

	public bool IsValid() { }

}

