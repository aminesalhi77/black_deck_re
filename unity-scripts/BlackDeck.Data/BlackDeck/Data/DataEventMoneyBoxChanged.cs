namespace BlackDeck.Data;

public class DataEventMoneyBoxChanged : IDataEventMoneyBoxChanged, IDataEventBase, IEventBase
{
	public int Increment { get; }

	public bool IsMoneyBoxOfferReady { get; }

	public DataEventMoneyBoxChanged(int increment, bool isMoneyBoxOfferReady)
	{
	}
}
