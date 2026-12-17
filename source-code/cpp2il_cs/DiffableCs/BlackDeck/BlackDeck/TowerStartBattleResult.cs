namespace BlackDeck;

public sealed class TowerStartBattleResult : BaseResult
{
	[Nullable(1)]
	public IDataModelTowerLoot Reward; //Field offset: 0x18

	public TowerStartBattleResult() { }

}

