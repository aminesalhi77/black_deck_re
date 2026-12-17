namespace BlackDeck;

public sealed class TowerCheckpointClearedResult : BaseResult
{
	[Nullable(1)]
	public IDataModelTowerLoot Reward; //Field offset: 0x18

	public TowerCheckpointClearedResult() { }

}

