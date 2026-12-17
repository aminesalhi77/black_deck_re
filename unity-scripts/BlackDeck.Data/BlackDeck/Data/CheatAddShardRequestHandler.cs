namespace BlackDeck.Data;

internal class CheatAddShardRequestHandler : DataHandlerBase<CheatAddShardRequest, CheatAddShardResult>
{
	protected override bool HandleRequest(CheatAddShardRequest request, IDataRequestContext context)
	{
		return false;
	}
}
