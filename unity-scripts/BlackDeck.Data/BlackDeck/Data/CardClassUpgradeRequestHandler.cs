namespace BlackDeck.Data;

internal sealed class CardClassUpgradeRequestHandler : DataHandlerBase<CardClassUpgradeRequest, CardClassUpgradeRequestResult>
{
	protected override bool HandleRequest(CardClassUpgradeRequest request, IDataRequestContext context)
	{
		return false;
	}
}
