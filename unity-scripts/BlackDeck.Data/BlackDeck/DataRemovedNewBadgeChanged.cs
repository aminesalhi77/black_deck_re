namespace BlackDeck;

public class DataRemovedNewBadgeChanged : IDataRemovedNewBadgeChanged, IDataEventBase, IEventBase
{
	public IDataModelEquipment EquipmentId { get; set; }
}
