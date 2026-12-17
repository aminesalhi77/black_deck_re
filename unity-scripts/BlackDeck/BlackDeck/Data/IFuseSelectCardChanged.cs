namespace BlackDeck.Data;

public interface IFuseSelectCardChanged : IDataEventBase, IEventBase
{
	string FuseId { get; }

	int SlotIndex { get; }

	string FullCardId { get; }
}
