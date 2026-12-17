namespace BlackDeck;

public interface ICreateEquipmentManager
{
	IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel);
}
