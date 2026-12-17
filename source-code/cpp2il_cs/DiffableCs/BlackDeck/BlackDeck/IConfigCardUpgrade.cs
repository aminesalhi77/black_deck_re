namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCardUpgrade
{

	public IReadOnlyList<ObscuredInt> AbilityUpgradeSacrificePrices
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAscensionPrice> AscensionPrices
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ILevelExpList> CardLevelExp
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> CardMaxLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ObscuredInt> EvolveSacrificePrices
	{
		 get { } //Length: 0
	}

	public int GetBrewIndex
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> LevelUpSacrificeExp
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Single> LevelUpSacrificeExpMultByLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ObscuredInt> LevelUpSacrificePrices
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ISoulCraftPrice> SoulCraftPrices
	{
		 get { } //Length: 0
	}

	public int CardBaseMaxLevel(IConfigTownHallCardLevelsCap capConfig) { }

	public IReadOnlyList<ObscuredInt> get_AbilityUpgradeSacrificePrices() { }

	public IReadOnlyList<IAscensionPrice> get_AscensionPrices() { }

	public IReadOnlyList<ILevelExpList> get_CardLevelExp() { }

	public IReadOnlyList<Int32> get_CardMaxLevel() { }

	public IReadOnlyList<ObscuredInt> get_EvolveSacrificePrices() { }

	public int get_GetBrewIndex() { }

	public IReadOnlyList<Int32> get_LevelUpSacrificeExp() { }

	public IReadOnlyList<Single> get_LevelUpSacrificeExpMultByLevel() { }

	public IReadOnlyList<ObscuredInt> get_LevelUpSacrificePrices() { }

	public IReadOnlyList<ISoulCraftPrice> get_SoulCraftPrices() { }

	public void GetCardLevelByExp(int exp, int rank, int maxLevel, out int level, out int excessExp) { }

	public void GetCardLevelByExpClampToMaxLevel(int exp, int rank, int maxLevel, RarityType rarityType, IConfigTownHallCardLevelsCap capConfig, out int level, out int excessExp) { }

	public int GetCardLevelExp(int level, int rank) { }

	public int GetCardMaxLevel(int rank, RarityType rarityType, IConfigTownHallCardLevelsCap capConfig) { }

	public int GetEvolveClassPointsBonus(RarityType rarityType, int rank) { }

}

