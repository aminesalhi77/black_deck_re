namespace BlackDeck.Data;

internal class CheatAddCardsRequestHandler : DataHandlerBase<CheatAddCardsRequest, CheatAddCardsResult>
{
	protected override bool HandleRequest(CheatAddCardsRequest request, IDataRequestContext context)
	{
		return false;
	}
}
