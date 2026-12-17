using System;
using System.Collections.Generic;
using BlackDeck.Data;
using UnityEngine;

namespace BlackDeck.Features;

public sealed class FeatureCardSkinsConfigProvider : IFeatureCardSkinsConfigProvider
{
	private readonly IConfig _config;

	private readonly DataFeatureCardSkins _dataFeatureCardSkins;

	public FeatureCardSkinsConfigProvider(IConfig config, DataFeatureCardSkins dataFeatureCardSkins)
	{
	}

	public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId)
	{
		return null;
	}

	public IConfigCardSkin GetCardSkinConfig(string skinId)
	{
		return null;
	}

	public IConfigCardSkin TryGetCardSkinConfig(string skinId)
	{
		return null;
	}

	public IConfigCardSkin GetCardSkinConfig(string cardId, string skinId)
	{
		return null;
	}

	public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel)
	{
		return null;
	}

	public bool IsMaxSkinLevel(string cardId, string skinId, int skinLevel)
	{
		return false;
	}

	public int GetMaxSkinLevel(string cardId, string skinId)
	{
		return 0;
	}

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(string cardId, string skinId, int level)
	{
		return null;
	}

	public (ConfigEnums.ResourceType, int) GetSkinResetPrice()
	{
		return default;
	}

	public int GetResourceConversionRate()
	{
		return 0;
	}

	public Color GetSkinRarityColor(ConfigEnums.RarityType rarityType)
	{
		return default;
	}

	public Color GetSkinHangerColor(ConfigEnums.RarityType rarityType)
	{
		return default;
	}

	public bool IsCardSkinAvailable(DateTime current, string skinId)
	{
		return false;
	}
}
