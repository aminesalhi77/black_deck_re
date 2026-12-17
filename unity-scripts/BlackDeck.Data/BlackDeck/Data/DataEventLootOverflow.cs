namespace BlackDeck.Data;

public class DataEventLootOverflow : IDataEventLootOverflow, IDataEventBase, IEventBase
{
	public bool IsCards { get; set; }

	public bool IsEquipments { get; set; }
}
