using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;

namespace BlackDeck;

public interface IConfigCardUpgrade
{
	IReadOnlyList<int> CardMaxLevel { get; }

	IReadOnlyList<ILevelExpList> CardLevelExp { get; }

	IReadOnlyList<int> LevelUpSacrificeExp { get; }

	IReadOnlyList<float> LevelUpSacrificeExpMultByLevel { get; }

	IReadOnlyList<IAscensionPrice> AscensionPrices { get; }

	IReadOnlyList<ISoulCraftPrice> SoulCraftPrices { get; }

	int GetBrewIndex { get; }

	IReadOnlyList<ObscuredInt> LevelUpSacrificePrices { get; }

	IReadOnlyList<ObscuredInt> EvolveSacrificePrices { get; }

	IReadOnlyList<ObscuredInt> AbilityUpgradeSacrificePrices { get; }

	int CardBaseMaxLevel(IConfigTownHallCardLevelsCap capConfig);

	int GetCardMaxLevel(int rank, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig);

	int GetCardLevelExp(int level, int rank);

	void GetCardLevelByExp(int exp, int rank, int maxLevel, out int level, out int excessExp);

	void GetCardLevelByExpClampToMaxLevel(int exp, int rank, int maxLevel, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig, out int level, out int excessExp);

	int GetEvolveClassPointsBonus(ConfigEnums.RarityType rarityType, int rank);
}
