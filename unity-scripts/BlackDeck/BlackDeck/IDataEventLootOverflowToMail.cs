namespace BlackDeck;

public interface IDataEventLootOverflowToMail : IDataEventBase, IEventBase
{
	bool IsWaitReact { get; }

	bool IsCards { get; }

	bool IsEquipments { get; }
}
