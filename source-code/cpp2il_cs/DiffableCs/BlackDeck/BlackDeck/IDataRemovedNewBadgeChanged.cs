namespace BlackDeck;

public interface IDataRemovedNewBadgeChanged : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IDataModelEquipment EquipmentId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IDataModelEquipment get_EquipmentId() { }

}

