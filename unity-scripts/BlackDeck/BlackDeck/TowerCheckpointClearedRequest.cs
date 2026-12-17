namespace BlackDeck;

public sealed class TowerCheckpointClearedRequest : BaseRequest<TowerCheckpointClearedRequest, TowerCheckpointClearedResult>
{
	public ITowerCheckpointProgress Progress;

	public int Checkpoint;

	public int MaxProgress;

	public int MaxFloor;
}
