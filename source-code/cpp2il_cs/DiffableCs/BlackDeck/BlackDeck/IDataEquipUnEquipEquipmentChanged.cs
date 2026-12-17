namespace BlackDeck;

[NullableContext(1)]
public interface IDataEquipUnEquipEquipmentChanged : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelEquipment> EquipEquipmentID
	{
		 get { } //Length: 0
	}

	public bool IsAll
	{
		 get { } //Length: 0
	}

	public bool IsDestroy
	{
		 get { } //Length: 0
	}

	public EquipUnEquipEquipmentEventSource Source
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelEquipment> UnEquipEquipmentID
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IReadOnlyList<IDataModelEquipment> get_EquipEquipmentID() { }

	public bool get_IsAll() { }

	public bool get_IsDestroy() { }

	public EquipUnEquipEquipmentEventSource get_Source() { }

	public IReadOnlyList<IDataModelEquipment> get_UnEquipEquipmentID() { }

}

