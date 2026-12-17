using System.Collections.Generic;

namespace BlackDeck.Data;

internal class EquipOrUnEquipEquipmentRequestHandler : DataHandlerBase<EquipOrUnEquipEquipmentRequest, EquipOrUnEquipEquipmentRequestResult>
{
	protected override bool HandleRequest(EquipOrUnEquipEquipmentRequest request, IDataRequestContext context)
	{
		return false;
	}

	private static List<DataModelCard> GetCards(IDataRequestContext context, IEnumerable<string> cardsIds)
	{
		return null;
	}

	private DataModelDeck GetDeckByCardId(string cardId, IDataRequestContext context)
	{
		return null;
	}
}
