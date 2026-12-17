namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildBossReward : IConfigGuildBossReward
{
	[FromCsv("$GuildBossType")]
	[HideInInspector]
	[SerializeField]
	internal GuildBossType guildBossType; //Field offset: 0x10
	[FromCsv("GuildBossDifficulty")]
	[HideInInspector]
	[SerializeField]
	internal GuildBossDifficulty guildBossDifficulty; //Field offset: 0x14
	[FromCsv("ScoreMin")]
	[SerializeField]
	internal int scoreMin; //Field offset: 0x18
	[FromCsv("ChestMin")]
	[SerializeField]
	private string chestMin; //Field offset: 0x20
	[FromCsv("ScoreNormal")]
	[SerializeField]
	internal int scoreNormal; //Field offset: 0x28
	[FromCsv("ChestNormal")]
	[SerializeField]
	internal string chestNormal; //Field offset: 0x30
	[FromCsv("ScoreGood")]
	[SerializeField]
	internal int scoreGood; //Field offset: 0x38
	[FromCsv("ChestGood")]
	[SerializeField]
	internal string chestGood; //Field offset: 0x40
	[FromCsv("ScoreMax")]
	[SerializeField]
	internal int scoreMax; //Field offset: 0x48
	[FromCsv("ChestMax")]
	[SerializeField]
	internal string chestMax; //Field offset: 0x50

	public override string ChestGood
	{
		 get { } //Length: 8
	}

	public override string ChestMax
	{
		 get { } //Length: 8
	}

	public override string ChestMin
	{
		 get { } //Length: 8
	}

	public override string ChestNormal
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> Chests
	{
		 get { } //Length: 496
	}

	public override int ScoreGood
	{
		 get { } //Length: 8
	}

	public override int ScoreMax
	{
		 get { } //Length: 8
	}

	public override int ScoreMin
	{
		 get { } //Length: 8
	}

	public override int ScoreNormal
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> Scores
	{
		 get { } //Length: 480
	}

	public ConfigGuildBossReward() { }

	public override string get_ChestGood() { }

	public override string get_ChestMax() { }

	public override string get_ChestMin() { }

	public override string get_ChestNormal() { }

	public override IReadOnlyList<String> get_Chests() { }

	public override int get_ScoreGood() { }

	public override int get_ScoreMax() { }

	public override int get_ScoreMin() { }

	public override int get_ScoreNormal() { }

	public override IReadOnlyList<Int32> get_Scores() { }

	public override string GetChest(long score) { }

}

