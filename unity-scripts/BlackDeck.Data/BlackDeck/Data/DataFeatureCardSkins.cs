using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureCardSkins : DataFeatureBase
{
	private readonly Dictionary<string, IConfigCardSkin> _cardSkinsBySkinIdConfigsCache;

	private readonly Dictionary<(string skinId, int skinLevel), IConfigCardSkinStatLevel> _statLevelCache;

	private readonly Dictionary<(string cardId, string skinId, int level), IConfigCardSkinUpgradeLevel> _upgradeLevelCache;

	private readonly Dictionary<(string cardId, string skinId), IConfigCardSkin> _skinConfigCache;

	private readonly Dictionary<(string cardId, string skinId), IConfigCardSkinStatLevel> _skinStatsMaxLevelCache;

	private readonly Dictionary<string, IReadOnlyList<IConfigCardSkin>> _cardSkinsByCardIdConfigsCache;

	public IConfigCardSkin GetCardSkinConfig(string skinId)
	{
		return null;
	}

	public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId)
	{
		return null;
	}

	public IConfigCardSkin GetCardSkinConfig(string cardId, string skinId)
	{
		return null;
	}

	public int GetMaxSkinLevel(string cardId, string skinId)
	{
		return 0;
	}

	public IConfigCardSkin TryGetCardSkinConfig(string skinId)
	{
		return null;
	}

	public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel)
	{
		return null;
	}

	public IReadOnlyDictionary<ConfigEnums.AbilityStatsType, float> GetAttachedSkinsStats(List<NetworkPlayerDeckCardSkin> cardSkins)
	{
		return null;
	}

	private void UpdateCardSkinStat(Dictionary<ConfigEnums.AbilityStatsType, float> stats, ConfigEnums.AbilityStatsType statType, float value)
	{
	}

	public bool IsCardSupportSkins(IDeckCard card)
	{
		return false;
	}

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(string cardId, string skinId, int level)
	{
		return null;
	}

	public IConfigCardSkinUpgradeLevel GetCardSkinUpgradeLevelConfig(string cardId, string skinId, int level)
	{
		return null;
	}

	public bool IsCardSkinsLocked()
	{
		return false;
	}

	public int GetAvatarSkinUnlockLevel()
	{
		return 0;
	}
}
