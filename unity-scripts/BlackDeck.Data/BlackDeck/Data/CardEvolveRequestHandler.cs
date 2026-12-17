namespace BlackDeck.Data;

internal class CardEvolveRequestHandler : DataHandlerBase<CardEvolveRequest, CardEvolveResult>
{
	protected override bool HandleRequest(CardEvolveRequest request, IDataRequestContext context)
	{
		return false;
	}
}
