namespace BlackDeck.Data;

internal class RemoveNewBadgeEquipmentRequestHandler : DataHandlerBase<RemoveNewBadgeEquipmentRequest, RemoveNewBadgeEquipmentRequestResult>
{
	protected override bool HandleRequest(RemoveNewBadgeEquipmentRequest request, IDataRequestContext context)
	{
		return false;
	}
}
