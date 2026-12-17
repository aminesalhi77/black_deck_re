using System.Collections.Generic;

namespace BlackDeck;

public sealed class TownHallUpgradeRequest : BaseRequest<TownHallUpgradeRequest, TownHallUpgradeResult>
{
	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> UpgradePrice;

	public ConfigEnums.FractionType FractionType;
}
