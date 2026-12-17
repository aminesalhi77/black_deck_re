namespace BlackDeck;

[NullableContext(1)]
public interface ICreateEquipmentManager
{

	public IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel) { }

}

