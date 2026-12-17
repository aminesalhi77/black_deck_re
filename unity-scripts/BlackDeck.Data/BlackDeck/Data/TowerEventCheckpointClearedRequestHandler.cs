namespace BlackDeck.Data;

internal class TowerEventCheckpointClearedRequestHandler : DataHandlerBase<TowerCheckpointClearedRequest, TowerCheckpointClearedResult>
{
	protected override bool HandleRequest(TowerCheckpointClearedRequest request, IDataRequestContext context)
	{
		return false;
	}
}
