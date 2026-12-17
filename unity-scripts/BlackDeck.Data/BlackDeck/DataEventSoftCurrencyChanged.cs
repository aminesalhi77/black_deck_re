namespace BlackDeck;

public class DataEventSoftCurrencyChanged : IDataEventSoftCurrencyChanged, IDataEventBase, IEventBase
{
	public string SoftCurrencyId { get; }

	public int Count { get; }

	public int NewValue { get; }

	public DataEventSoftCurrencyChanged(string softCurrencyId, int count, int newValue)
	{
	}
}
