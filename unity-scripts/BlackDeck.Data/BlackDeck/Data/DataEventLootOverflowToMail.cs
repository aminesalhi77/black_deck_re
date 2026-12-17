namespace BlackDeck.Data;

public sealed class DataEventLootOverflowToMail : IDataEventLootOverflowToMail, IDataEventBase, IEventBase
{
	public bool IsWaitReact { get; set; }

	public bool IsCards { get; set; }

	public bool IsEquipments { get; set; }
}
