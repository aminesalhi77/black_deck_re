namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardSkinsConfigProvider
{

	public IConfigCardSkin GetCardSkinConfig(string skinId) { }

	public IConfigCardSkin GetCardSkinConfig(string cardId, string skinId) { }

	public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId) { }

	public int GetMaxSkinLevel(string cardId, string skinId) { }

	public int GetResourceConversionRate() { }

	public Color GetSkinHangerColor(RarityType rarityType) { }

	public Color GetSkinRarityColor(RarityType rarityType) { }

	[NullableContext(0)]
	public ValueTuple<ResourceType, Int32> GetSkinResetPrice() { }

	public IReadOnlyDictionary<ResourceType, Int32> GetSkinResetResources(string cardId, string skinId, int level) { }

	public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel) { }

	public bool IsCardSkinAvailable(DateTime current, string skinId) { }

	public bool IsMaxSkinLevel(string cardId, string skinId, int skinLevel) { }

	public IConfigCardSkin TryGetCardSkinConfig(string skinId) { }

}

