using System.Collections.Generic;

namespace BlackDeck;

public class GodsDeckEquipUnEquipRequest : BaseRequest<GodsDeckEquipUnEquipRequest, GodsDeckEquipUnEquipRequestResult>
{
	public string DeckSid;

	public Dictionary<DeckCardEquipUnEquip, List<string>> ChangedCardsMap;

	public List<string> AllCardIds;

	public BigNumber PreviousDeckPower;
}
