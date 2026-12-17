namespace BlackDeck;

public interface IDataRemovedNewBadgeChanged : IDataEventBase, IEventBase
{
	IDataModelEquipment EquipmentId { get; }
}
