namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLiveOpsLeaderboard : IConfigLiveOpsLeaderboard
{
	[FromCsv("%LeaderboardMinPosition")]
	[SerializeField]
	internal int minPosition; //Field offset: 0x10
	[FromCsv("LeaderboardMaxPosition")]
	[SerializeField]
	internal int maxPosition; //Field offset: 0x14
	[SerializeField]
	internal List<DataLootConfig> loot; //Field offset: 0x18

	public override IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 8
	}

	public override int MaxPosition
	{
		 get { } //Length: 8
	}

	public override int MinPosition
	{
		 get { } //Length: 8
	}

	public ConfigLiveOpsLeaderboard() { }

	public override IReadOnlyList<IDataLootConfig> get_Loot() { }

	public override int get_MaxPosition() { }

	public override int get_MinPosition() { }

}

