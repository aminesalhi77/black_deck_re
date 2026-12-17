namespace BlackDeck;

public interface IDataEventLootOverflow : IDataEventBase, IEventBase
{
	bool IsCards { get; }

	bool IsEquipments { get; }
}
