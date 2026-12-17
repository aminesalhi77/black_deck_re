namespace BlackDeck.Data;

public interface IDataEventMoneyBoxChanged : IDataEventBase, IEventBase
{

	public int Increment
	{
		 get { } //Length: 0
	}

	public bool IsMoneyBoxOfferReady
	{
		 get { } //Length: 0
	}

	public int get_Increment() { }

	public bool get_IsMoneyBoxOfferReady() { }

}

