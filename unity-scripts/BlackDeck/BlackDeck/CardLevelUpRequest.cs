using System.Collections.Generic;

namespace BlackDeck;

public class CardLevelUpRequest : BaseRequest<CardLevelUpRequest, CardLevelUpResult>
{
	public string TargetCard;

	public IReadOnlyList<string> SacrificeCardIds;

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> SacrificeResources;
}
