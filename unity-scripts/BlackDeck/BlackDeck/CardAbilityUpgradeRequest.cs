using System.Collections.Generic;

namespace BlackDeck;

public class CardAbilityUpgradeRequest : BaseRequest<CardAbilityUpgradeRequest, CardAbilityUpgradeResult>
{
	public string TargetCard;

	public IReadOnlyList<string> SacrificeCardIds;

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> SacrificeResources;
}
