namespace BlackDeck;

public interface IDataEventAdRewardsNotEnoughShowed : IDataEventBase, IEventBase
{

	public int RefillAmount
	{
		 get { } //Length: 0
	}

	public int get_RefillAmount() { }

}

