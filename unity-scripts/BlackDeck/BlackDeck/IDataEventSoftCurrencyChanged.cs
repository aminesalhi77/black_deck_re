namespace BlackDeck;

public interface IDataEventSoftCurrencyChanged : IDataEventBase, IEventBase
{
	string SoftCurrencyId { get; }

	int Count { get; }

	int NewValue { get; }
}
