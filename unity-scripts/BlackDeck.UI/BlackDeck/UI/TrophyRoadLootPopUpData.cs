namespace BlackDeck.UI;

public class TrophyRoadLootPopUpData : BaseLootPopUpData
{
	public IConfigLiveOpsEvent EventConfig { get; }

	public int LevelLock { get; }

	public int LevelsCount { get; }

	public TrophyRoadLootPopUpData(IConfigLiveOpsEvent eventConfig, IDataModelItem rewardData, int levelLock, int levelsCount)
	{
	}
}
