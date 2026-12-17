using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestTraitLevelUp : BaseRequest<DataRequestTraitLevelUp, DataResultTraitLevelUp>
{
	public string UpgradeCardId;

	public IReadOnlyList<string> SacrificeCardIds;

	public IReadOnlyList<(ConfigEnums.ResourceType resource, int rarity, int amount)> SacrificeEvolveResources;
}
