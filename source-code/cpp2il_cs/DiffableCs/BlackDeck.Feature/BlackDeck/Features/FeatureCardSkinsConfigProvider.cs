namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureCardSkinsConfigProvider : IFeatureCardSkinsConfigProvider
{
	private readonly IConfig _config; //Field offset: 0x10
	private readonly DataFeatureCardSkins _dataFeatureCardSkins; //Field offset: 0x18

	public FeatureCardSkinsConfigProvider(IConfig config, DataFeatureCardSkins dataFeatureCardSkins) { }

	public override IConfigCardSkin GetCardSkinConfig(string skinId) { }

	public override IConfigCardSkin GetCardSkinConfig(string cardId, string skinId) { }

	public override IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId) { }

	public override int GetMaxSkinLevel(string cardId, string skinId) { }

	public override int GetResourceConversionRate() { }

	public override Color GetSkinHangerColor(RarityType rarityType) { }

	public override Color GetSkinRarityColor(RarityType rarityType) { }

	[NullableContext(0)]
	public override ValueTuple<ResourceType, Int32> GetSkinResetPrice() { }

	public override IReadOnlyDictionary<ResourceType, Int32> GetSkinResetResources(string cardId, string skinId, int level) { }

	public override IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel) { }

	public override bool IsCardSkinAvailable(DateTime current, string skinId) { }

	public override bool IsMaxSkinLevel(string cardId, string skinId, int skinLevel) { }

	public override IConfigCardSkin TryGetCardSkinConfig(string skinId) { }

}

