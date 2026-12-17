namespace BlackDeck.Data;

internal class CheatRemoveAllEquipmentsRequestHandler : DataHandlerBase<CheatRemoveAllEquipmentsRequest, CheatRemoveAllEquipmentsRequestResult>
{
	protected override bool HandleRequest(CheatRemoveAllEquipmentsRequest request, IDataRequestContext context)
	{
		return false;
	}
}
