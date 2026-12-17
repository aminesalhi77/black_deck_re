namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class TowerEventCheckpointClearedRequestHandler : DataHandlerBase<TowerCheckpointClearedRequest, TowerCheckpointClearedResult>
{

	public TowerEventCheckpointClearedRequestHandler() { }

	protected virtual bool HandleRequest(TowerCheckpointClearedRequest request, IDataRequestContext context) { }

}

