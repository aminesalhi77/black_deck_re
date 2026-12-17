namespace BlackDeck.Data;

internal class CheatSetTowerCheckpointRequestHandler : DataHandlerBase<CheatSetTowerCheckpointRequest, CheatSetTowerCheckpointResult>
{
	protected override bool HandleRequest(CheatSetTowerCheckpointRequest request, IDataRequestContext context)
	{
		return false;
	}
}
