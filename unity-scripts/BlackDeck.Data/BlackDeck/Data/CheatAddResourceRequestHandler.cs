namespace BlackDeck.Data;

internal class CheatAddResourceRequestHandler : DataHandlerBase<CheatAddResourceRequest, CheatAddResourceResult>
{
	protected override bool HandleRequest(CheatAddResourceRequest request, IDataRequestContext context)
	{
		return false;
	}
}
