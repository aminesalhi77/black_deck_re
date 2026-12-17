namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CheatSetTowerCheckpointRequest : BaseRequest<CheatSetTowerCheckpointRequest, CheatSetTowerCheckpointResult>
{
	public int Checkpoint; //Field offset: 0x48

	[JsonConstructor]
	public CheatSetTowerCheckpointRequest() { }

	public CheatSetTowerCheckpointRequest(int checkpoint) { }

}

