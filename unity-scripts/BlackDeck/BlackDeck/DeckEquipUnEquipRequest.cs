using System.Collections.Generic;

namespace BlackDeck;

public class DeckEquipUnEquipRequest : BaseRequest<DeckEquipUnEquipRequest, DeckEquipUnEquipRequestResult>
{
	public string DeckSid;

	public bool IsActive;

	public string LeaderId;

	public Dictionary<DeckCardEquipUnEquip, List<string>> ChangedCardsMap;

	public bool IsFrozenDeck;

	public List<string> AllUnitCardIds;
}
