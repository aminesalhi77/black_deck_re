namespace BlackDeck.Data;

public class DataEventAdRewardsNotEnoughShowed : IDataEventAdRewardsNotEnoughShowed, IDataEventBase, IEventBase
{
	public int RefillAmount;

	int IDataEventAdRewardsNotEnoughShowed.RefillAmount => 0;
}
