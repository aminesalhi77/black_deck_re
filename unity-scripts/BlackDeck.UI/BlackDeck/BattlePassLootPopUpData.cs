using BlackDeck.UI;

namespace BlackDeck;

public class BattlePassLootPopUpData : BaseLootPopUpData
{
	public DataTypes.MissionType MissionType { get; }

	public bool IsBonus { get; }

	public int LevelLock { get; }

	public bool IsPassLocked { get; }

	public BattlePassLootPopUpData(IDataModelItem lootItem, string description, DataTypes.MissionType missionType, bool isBonus = false, bool isPassLocked = false, int levelLock = -1)
	{
	}
}
