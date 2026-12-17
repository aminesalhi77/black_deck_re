namespace BlackDeck;

public class DataLevelUpEquipmentChanged : IDataLevelUpEquipmentChanged, IDataEventBase, IEventBase
{
	public IDataModelEquipment LevelUpEquipment { get; }

	public bool IsSuccess { get; }

	public int Price { get; }

	public int StartLevel { get; }

	public DataLevelUpEquipmentChanged(IDataModelEquipment levelUpEquipment, bool isSuccess, int price, int startLevel)
	{
	}
}
