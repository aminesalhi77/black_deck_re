namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigArenaLeague : IConfigArenaLeague
{
	[FromCsv("League")]
	[SerializeField]
	internal Leagues league; //Field offset: 0x10
	[FromCsv("Cups")]
	[SerializeField]
	internal int cups; //Field offset: 0x14
	[FromCsv("Player Speed")]
	[SerializeField]
	internal int playerSpeed; //Field offset: 0x18
	[FromCsv("Player Shift")]
	[SerializeField]
	internal int playerShift; //Field offset: 0x1C
	[FromCsv("Player Curve Multiplier")]
	[SerializeField]
	internal int playerCurveMultiplier; //Field offset: 0x20
	[FromCsv("MinRatingChange")]
	[SerializeField]
	internal int minRatingChange; //Field offset: 0x24
	[FromCsv("WinMult")]
	[SerializeField]
	internal float winMult; //Field offset: 0x28
	[FromCsv("Deck Bonus")]
	[SerializeField]
	internal int deckBonus; //Field offset: 0x2C
	[FromCsv("Enemies Count")]
	[SerializeField]
	internal int enemiesCount; //Field offset: 0x30
	[FromCsv("Min Rating Increment Hard")]
	[SerializeField]
	internal float minRatingIncrementHard; //Field offset: 0x34
	[FromCsv("Max Rating Increment Hard")]
	[SerializeField]
	internal float maxRatingIncrementHard; //Field offset: 0x38
	[FromCsv("Min DP Increment Hard")]
	[SerializeField]
	internal float minDPIncrementHard; //Field offset: 0x3C
	[FromCsv("Max DP Increment Hard")]
	[SerializeField]
	internal float maxDPIncrementHard; //Field offset: 0x40
	[FromCsv("Rating Step Hard")]
	[SerializeField]
	internal float ratingStepHard; //Field offset: 0x44
	[FromCsv("DP Step Hard")]
	[SerializeField]
	internal float dpStepHard; //Field offset: 0x48
	[FromCsv("Min Rating Increment Medium")]
	[SerializeField]
	internal float minRatingIncrementMedium; //Field offset: 0x4C
	[FromCsv("Max Rating Increment Medium")]
	[SerializeField]
	internal float maxRatingIncrementMedium; //Field offset: 0x50
	[FromCsv("Min DP Medium")]
	[SerializeField]
	internal float minDPMedium; //Field offset: 0x54
	[FromCsv("Max DP Medium")]
	[SerializeField]
	internal float maxDPMedium; //Field offset: 0x58
	[FromCsv("Rating Step Medium")]
	[SerializeField]
	internal float ratingStepMedium; //Field offset: 0x5C
	[FromCsv("DP Step Medium")]
	[SerializeField]
	internal float dpStepMedium; //Field offset: 0x60
	[FromCsv("Min Rating Decrement Easy")]
	[SerializeField]
	internal float minRatingDecrementEasy; //Field offset: 0x64
	[FromCsv("Max Rating Decrement Easy")]
	[SerializeField]
	internal float maxRatingDecrementEasy; //Field offset: 0x68
	[FromCsv("Min DP Easy")]
	[SerializeField]
	internal float minDPEasy; //Field offset: 0x6C
	[FromCsv("Max DP Easy")]
	[SerializeField]
	internal float maxDPEasy; //Field offset: 0x70
	[FromCsv("Rating Step Easy")]
	[SerializeField]
	internal float ratingStepEasy; //Field offset: 0x74
	[FromCsv("DP Step Easy")]
	[SerializeField]
	internal float dpStepEasy; //Field offset: 0x78
	[FromCsv("Rank Search Step")]
	[SerializeField]
	internal int rankSearchStep; //Field offset: 0x7C
	[FromCsv("LootPackageRanking")]
	[SerializeField]
	internal string lootPackageRanking; //Field offset: 0x80
	[FromCsv("LootPackageTop100")]
	[SerializeField]
	internal string lootPackageTop100; //Field offset: 0x88
	[FromCsv("MissionPrefix")]
	[SerializeField]
	internal string missionPrefix; //Field offset: 0x90
	[SerializeField]
	internal List<DataLootConfig> rewardWin; //Field offset: 0x98

	private override int BlackDeck.IConfigArenaLeague.Cups
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigArenaLeague.DeckBonus
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.DPStepEasy
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.DPStepHard
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.DPStepMedium
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigArenaLeague.EnemiesCount
	{
		private get { } //Length: 8
	}

	private override Leagues BlackDeck.IConfigArenaLeague.League
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigArenaLeague.LootPackageRanking
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigArenaLeague.LootPackageTop100
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MaxDPEasy
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MaxDPIncrementHard
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MaxDPMedium
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MaxRatingDecrementEasy
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MaxRatingIncrementHard
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MaxRatingIncrementMedium
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MinDPEasy
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MinDPIncrementHard
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MinDPMedium
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigArenaLeague.MinRatingChange
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MinRatingDecrementEasy
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MinRatingIncrementHard
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.MinRatingIncrementMedium
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigArenaLeague.MissionPrefix
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigArenaLeague.NameKey
	{
		private get { } //Length: 152
	}

	private override int BlackDeck.IConfigArenaLeague.PlayerCurveMultiplier
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigArenaLeague.PlayerShift
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigArenaLeague.PlayerSpeed
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigArenaLeague.RankSearchStep
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.RatingStepEasy
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.RatingStepHard
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.RatingStepMedium
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigArenaLeague.RewardWin
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigArenaLeague.WinMult
	{
		private get { } //Length: 8
	}

	public ConfigArenaLeague(List<DataLootConfig> rewardWin) { }

	private override int BlackDeck.IConfigArenaLeague.get_Cups() { }

	private override int BlackDeck.IConfigArenaLeague.get_DeckBonus() { }

	private override float BlackDeck.IConfigArenaLeague.get_DPStepEasy() { }

	private override float BlackDeck.IConfigArenaLeague.get_DPStepHard() { }

	private override float BlackDeck.IConfigArenaLeague.get_DPStepMedium() { }

	private override int BlackDeck.IConfigArenaLeague.get_EnemiesCount() { }

	private override Leagues BlackDeck.IConfigArenaLeague.get_League() { }

	private override string BlackDeck.IConfigArenaLeague.get_LootPackageRanking() { }

	private override string BlackDeck.IConfigArenaLeague.get_LootPackageTop100() { }

	private override float BlackDeck.IConfigArenaLeague.get_MaxDPEasy() { }

	private override float BlackDeck.IConfigArenaLeague.get_MaxDPIncrementHard() { }

	private override float BlackDeck.IConfigArenaLeague.get_MaxDPMedium() { }

	private override float BlackDeck.IConfigArenaLeague.get_MaxRatingDecrementEasy() { }

	private override float BlackDeck.IConfigArenaLeague.get_MaxRatingIncrementHard() { }

	private override float BlackDeck.IConfigArenaLeague.get_MaxRatingIncrementMedium() { }

	private override float BlackDeck.IConfigArenaLeague.get_MinDPEasy() { }

	private override float BlackDeck.IConfigArenaLeague.get_MinDPIncrementHard() { }

	private override float BlackDeck.IConfigArenaLeague.get_MinDPMedium() { }

	private override int BlackDeck.IConfigArenaLeague.get_MinRatingChange() { }

	private override float BlackDeck.IConfigArenaLeague.get_MinRatingDecrementEasy() { }

	private override float BlackDeck.IConfigArenaLeague.get_MinRatingIncrementHard() { }

	private override float BlackDeck.IConfigArenaLeague.get_MinRatingIncrementMedium() { }

	private override string BlackDeck.IConfigArenaLeague.get_MissionPrefix() { }

	private override string BlackDeck.IConfigArenaLeague.get_NameKey() { }

	private override int BlackDeck.IConfigArenaLeague.get_PlayerCurveMultiplier() { }

	private override int BlackDeck.IConfigArenaLeague.get_PlayerShift() { }

	private override int BlackDeck.IConfigArenaLeague.get_PlayerSpeed() { }

	private override int BlackDeck.IConfigArenaLeague.get_RankSearchStep() { }

	private override float BlackDeck.IConfigArenaLeague.get_RatingStepEasy() { }

	private override float BlackDeck.IConfigArenaLeague.get_RatingStepHard() { }

	private override float BlackDeck.IConfigArenaLeague.get_RatingStepMedium() { }

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigArenaLeague.get_RewardWin() { }

	private override float BlackDeck.IConfigArenaLeague.get_WinMult() { }

	public void UpdateFrom(ConfigArenaLeague originalLeague) { }

}

