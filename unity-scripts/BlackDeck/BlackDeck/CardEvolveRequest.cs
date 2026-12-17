using System.Collections.Generic;

namespace BlackDeck;

public class CardEvolveRequest : BaseRequest<CardEvolveRequest, CardEvolveResult>
{
	public string TargetCard;

	public IReadOnlyList<string> SacrificeCardIds;

	public IReadOnlyList<(ConfigEnums.ResourceType resource, int rarity, int amount)> SacrificeEvolveResources;
}
