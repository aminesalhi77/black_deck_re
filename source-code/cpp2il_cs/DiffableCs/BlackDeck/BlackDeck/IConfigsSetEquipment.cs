namespace BlackDeck;

[NullableContext(1)]
public interface IConfigsSetEquipment
{

	public IReadOnlyList<IConfigSetEquipment> SetEquipmentConfigs
	{
		 get { } //Length: 0
	}

	public IConfigSetEquipment Get(string setId) { }

	public IReadOnlyList<IConfigSetEquipment> get_SetEquipmentConfigs() { }

}

