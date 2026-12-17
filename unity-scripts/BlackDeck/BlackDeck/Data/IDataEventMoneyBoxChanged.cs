namespace BlackDeck.Data;

public interface IDataEventMoneyBoxChanged : IDataEventBase, IEventBase
{
	int Increment { get; }

	bool IsMoneyBoxOfferReady { get; }
}
