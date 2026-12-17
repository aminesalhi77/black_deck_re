namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class TowerCheckpointClearedRequest : BaseRequest<TowerCheckpointClearedRequest, TowerCheckpointClearedResult>
{
	public ITowerCheckpointProgress Progress; //Field offset: 0x48
	public int Checkpoint; //Field offset: 0x50
	public int MaxProgress; //Field offset: 0x54
	public int MaxFloor; //Field offset: 0x58

	public TowerCheckpointClearedRequest() { }

}

