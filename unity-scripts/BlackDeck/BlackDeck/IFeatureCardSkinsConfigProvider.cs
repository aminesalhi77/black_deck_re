using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureCardSkinsConfigProvider
{
	IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId);

	IConfigCardSkin GetCardSkinConfig(string skinId);

	IConfigCardSkin TryGetCardSkinConfig(string skinId);

	IConfigCardSkin GetCardSkinConfig(string cardId, string skinId);

	IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel);

	bool IsMaxSkinLevel(string cardId, string skinId, int skinLevel);

	int GetMaxSkinLevel(string cardId, string skinId);

	IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(string cardId, string skinId, int level);

	(ConfigEnums.ResourceType, int) GetSkinResetPrice();

	int GetResourceConversionRate();

	Color GetSkinRarityColor(ConfigEnums.RarityType rarityType);

	Color GetSkinHangerColor(ConfigEnums.RarityType rarityType);

	bool IsCardSkinAvailable(DateTime current, string skinId);
}
