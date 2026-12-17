namespace BlackDeck;

public interface IDataLevelUpEquipmentChanged : IDataEventBase, IEventBase
{
	IDataModelEquipment LevelUpEquipment { get; }

	bool IsSuccess { get; }

	int Price { get; }

	int StartLevel { get; }
}
