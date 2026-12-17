namespace BlackDeck.Data;

internal class CheatResetTowerRequestHandler : DataHandlerBase<CheatResetTowerRequest, CheatResetTowerResult>
{
	protected override bool HandleRequest(CheatResetTowerRequest request, IDataRequestContext context)
	{
		return false;
	}
}
