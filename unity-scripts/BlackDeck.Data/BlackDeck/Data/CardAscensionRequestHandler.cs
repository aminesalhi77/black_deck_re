namespace BlackDeck.Data;

internal class CardAscensionRequestHandler : DataHandlerBase<CardAscensionRequest, CardAscensionResult>
{
	protected override bool HandleRequest(CardAscensionRequest request, IDataRequestContext context)
	{
		return false;
	}
}
