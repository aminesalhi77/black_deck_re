using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigFoil
{
	ConfigEnums.ResourceType EssenceResourceType { get; }

	string EssenceShopPackCategory { get; }

	IReadOnlyList<IConfigFoilLevel> ConfigFoilLevels { get; }

	int MaxFoilLevel { get; }

	IConfigFoilLevel GetFoilLevelConfigByLevel(int foilLevel);

	bool IsMaxFoilLevel(int foilLevel);

	int CalculateReturnEssenceAmount(ConfigEnums.RarityType rarityType, int foilLevel);
}
